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
    const String TITLE = "Zombie Road";

    int screenWidth = 1280;
    int screenHeight = 720;
    int targetFPS = 240;
    int tileSize = 32;

    Renderer renderer;
    Camera camera;
    Player player;

    static TileMap tileMap;
    EventLog eventLog;
    List<Entity> entities;

    int turns = 0;

    static int PANEL_WIDTH = 256;
    static int STATUS_HEIGHT = 64;

    public Game()
    {
        PANEL_WIDTH = (int)(screenWidth * 0.25);
        STATUS_HEIGHT = (int)(screenHeight * 0.10);

        renderer = new Renderer(
            TITLE,
            screenWidth,
            screenHeight,
            PANEL_WIDTH,
            STATUS_HEIGHT,
            tileSize,
            targetFPS
        );
        renderer.loadAtlas("assets/CP437.png");

        eventLog = new EventLog();

        player = new Player("Player", 100, 0, 0, eventLog);
        camera = new Camera(0, 0, renderer.tileWidth, renderer.tileHeight);

        entities = [player];

        tileMap = new TileMap();
        tileMap.generateMapFromImage("maps/map_01.png", entities, player, eventLog);
    }

    public void run()
    {
        FovSystem.computeFov(tileMap, player.x, player.y, 25);

        while (!Raylib.WindowShouldClose())
        {
            handleInput();

            int px = player.x;
            int py = player.y;

            bool madeTurn = player.handleInput(tileMap, entities);
            if (madeTurn)
            {
                turns++;

                foreach (Entity entity in entities) {
                    entity.update(tileMap, entities, player);
                }

                FovSystem.computeFov(tileMap, player.x, player.y, 25);
            }

            String playerModeText = player.playerMode switch
            {
                Player.PlayerMode.INTERACT_MODE => "INTERACT MODE",
                Player.PlayerMode.PEEK_MODE     => "PEEK MODE",
                _                               => "NORMAL MODE"
            };

            camera.centerOnPosition(player.x, player.y, renderer.viewWidth, renderer.viewHeight);

            Raylib.BeginDrawing();
            renderer.render(tileMap, entities, camera);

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

    private void handleInput()
    {
        float wheel = Raylib.GetMouseWheelMove();
        bool up   = Raylib.IsKeyPressed(KeyboardKey.Minus);
        bool down = Raylib.IsKeyPressed(KeyboardKey.Equal);
        int delta = 0;
        int incr = 4;

        if (wheel != 0) delta = wheel > 0 ? -incr : incr;
        else if (up)    delta = up ? incr : -incr;
        else if (down)  delta = down ? -incr : incr;
        
        renderer.setTileHeight(renderer.tileHeight + delta);
        camera.tileWidth = renderer.tileWidth;
        camera.tileHeight = renderer.tileHeight;
    }
}
