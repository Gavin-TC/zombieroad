using Raylib_cs;
using System.Collections;
using System.Numerics;
using zombieroad.src.entities;
using zombieroad.src.rendering;
using zombieroad.src.systems;
using zombieroad.src.tiles;

namespace zombieroad.src;

public class Game
{
    const String Title = "Zombie Road";

    int screenWidth = 1280;
    int screenHeight = 720;
    int targetFPS = 240;
    int tileSize = 32;

    Renderer renderer;
    Camera camera;
    Player player;

    static TileMap tileMap;
    EventLog log;
    EventLogView logView;
    List<Entity> entities;

    int turns = 0;

    static int panelWidth = 256;
    static int statusHeight = 64;

    public Game()
    {
        panelWidth = (int)(screenWidth * 0.25);
        statusHeight = (int)(screenHeight * 0.10);

        renderer = new Renderer(
            Title,
            screenWidth,
            screenHeight,
            panelWidth,
            statusHeight,
            tileSize,
            targetFPS
        );
        renderer.LoadAtlas("assets/CP437.png");

        log = new EventLog();
        logView = new EventLogView(log);

        player = new Player("Player", 100, 0, 0, log);
        camera = new Camera(0, 0, renderer.TileWidth, renderer.TileHeight);

        entities = [player];

        tileMap = new TileMap();
        tileMap.GenerateMapFromImage("maps/map_01.png", entities, player, log);
    }

    public void Run()
    {
        FovSystem.ComputeFov(tileMap, player.X, player.Y, 25);

        while (!Raylib.WindowShouldClose())
        {
            HandleInput();

            int px = player.X;
            int py = player.Y;

            bool madeTurn = player.HandleInput(tileMap, entities);
            if (madeTurn)
            {
                turns++;

                foreach (Entity entity in entities)
                {
                    entity.Update(tileMap, entities, player);
                }

                FovSystem.ComputeFov(tileMap, player.X, player.Y, 25);
            }

            String playerModeText = player.Mode switch
            {
                Player.PlayerMode.InteractMode => "INTERACT MODE",
                Player.PlayerMode.PeekMode => "PEEK MODE",
                _ => "NORMAL MODE"
            };

            camera.CenterOnPosition(player.X, player.Y, renderer.ViewWidth, renderer.ViewHeight);

            Raylib.BeginDrawing();
            renderer.Render(tileMap, entities, camera);
            logView.Draw(renderer.ViewWidth,
                         statusHeight,
                         screenWidth - renderer.ViewWidth,
                         screenHeight - statusHeight);
            Raylib.DrawText($"turn #{turns}", 5, 5, 32, Color.White);
            Raylib.DrawText(
                playerModeText,
                screenWidth / 2 - Raylib.MeasureText(playerModeText, 32) / 2,
                5,
                32,
                Color.White
            );

            Raylib.EndDrawing();
        }
    }

    private void HandleInput()
    {
        float wheel = Raylib.GetMouseWheelMove();
        bool up = Raylib.IsKeyPressed(KeyboardKey.Minus);
        bool down = Raylib.IsKeyPressed(KeyboardKey.Equal);
        int delta = 0;
        int incr = 4;

        if (wheel != 0) delta = wheel > 0 ? -incr : incr;
        else if (up) delta = up ? incr : -incr;
        else if (down) delta = down ? -incr : incr;

        renderer.SetTileHeight(renderer.TileHeight + delta);
        camera.TileWidth = renderer.TileWidth;
        camera.TileHeight = renderer.TileHeight;
    }
}
