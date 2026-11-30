using Raylib_cs;
using System.Numerics;
using zombieroad.src.entities;
using zombieroad.src.tiles;

namespace zombieroad.src.rendering;

public class Renderer
{
    private const int AtlasColumns = 32;
    private const int AtlasRows = 8;

    private String title;

    private int screenWidth;
    private int screenHeight;

    public int ViewWidth { get; private set; }
    public int ViewHeight { get; private set; }
    private int viewOffsetX;
    private int viewOffsetY;
    private int statusHeight;
    private int panelWidth;

    public int TileSize { get; private set; }
    private int targetFPS = 240;

    private int cellWidth;
    private int cellHeight;

    public int TileWidth { get; private set; }
    public int TileHeight { get; private set; }

    private Texture2D atlas;

    // Sets up Renderer object and initializes Raylib
    public Renderer(String title,
                    int screenWidth,
                    int screenHeight,
                    int panelWidth,
                    int statusHeight,
                    int tileSize,
                    int targetFPS)
    {
        this.title = title;
        this.screenWidth = screenWidth;
        this.screenHeight = screenHeight;
        this.panelWidth = panelWidth;
        this.statusHeight = statusHeight;

        ViewWidth = screenWidth - panelWidth;
        ViewHeight = screenHeight - statusHeight;
        viewOffsetX = 0;
        viewOffsetY = statusHeight;

        TileSize = tileSize;
        this.targetFPS = targetFPS;

        InitRaylib();
    }

    private void InitRaylib()
    {
        Raylib.InitWindow(screenWidth, screenHeight, title);
        Raylib.SetTargetFPS(targetFPS);
        Raylib.SetExitKey(KeyboardKey.Null);
    }

    public void Render(TileMap tileMap, List<Entity> entities, Camera camera)
    {
        Raylib.ClearBackground(Color.Black);

        Raylib.BeginScissorMode(viewOffsetX, viewOffsetY, ViewWidth, ViewHeight);
        DrawFloor(tileMap, camera);
        DrawObjects(tileMap, entities, camera);
        Raylib.EndScissorMode();

        DrawUI(tileMap, entities);
    }

    private void DrawUI(TileMap tileMap, List<Entity> entities)
    {
        Raylib.DrawLine(0, statusHeight, screenWidth, statusHeight, Color.White);
        Raylib.DrawLine(ViewWidth, statusHeight, ViewWidth, screenHeight, Color.White);
    }

    private void DrawFloor(TileMap tileMap, Camera camera)
    {
        int cols = (ViewWidth / camera.TileWidth) + 1;
        int rows = (ViewHeight / camera.TileHeight) + 1;

        for (int sy = 0; sy < rows; sy++)
        {
            int worldY = camera.Y + sy;

            for (int sx = 0; sx < cols; sx++)
            {
                int worldX = camera.X + sx;

                if (!tileMap.InBounds(worldX, worldY)) continue;

                Tile tile = tileMap.GetFloor(worldX, worldY);
                Tile? obj = tileMap.GetObject(worldX, worldY);

                if (obj is not null && !obj.IsExplored) continue;

                if (!tile.IsExplored) continue;
                if (tile.Glyph == 0 || tile.Glyph == 32) continue;

                int pixelX = sx * camera.TileWidth + viewOffsetX;
                int pixelY = sy * camera.TileHeight + viewOffsetY;

                Rectangle srcRec = new Rectangle(
                    tile.Glyph % AtlasColumns * cellWidth,
                    tile.Glyph / AtlasColumns * cellHeight,
                    cellWidth,
                    cellHeight
                );
                Color color = (tile.IsExplored && !tile.IsVisible) ? new Color(40, 40, 40, 255) : tile.FgColor;
                Rectangle destRec = new Rectangle(pixelX, pixelY, camera.TileWidth, camera.TileHeight);

                Raylib.DrawTexturePro(atlas, srcRec, destRec, Vector2.Zero, 0.0f, color);
            }
        }
    }

    public void DrawObjects(TileMap tileMap, List<Entity> entities, Camera camera)
    {
        int cols = (ViewWidth / camera.TileWidth) + 1;
        int rows = (ViewHeight / camera.TileHeight) + 1;

        for (int sy = 0; sy < rows; sy++)
        {
            int worldY = camera.Y + sy;

            for (int sx = 0; sx < cols; sx++)
            {
                int worldX = camera.X + sx;
                if (!tileMap.InBounds(worldX, worldY)) continue;

                Tile? obj = tileMap.GetObject(worldX, worldY);
                if (obj is null || !obj.IsExplored) continue;

                int pixelX = sx * camera.TileWidth + viewOffsetX;
                int pixelY = sy * camera.TileHeight + viewOffsetY;

                Raylib.DrawRectangle(pixelX, pixelY, camera.TileWidth, camera.TileHeight, Color.Black);

                Rectangle srcRec = new Rectangle(
                    obj.Glyph % AtlasColumns * cellWidth,
                    obj.Glyph / AtlasColumns * cellHeight,
                    cellWidth,
                    cellHeight
                );
                Rectangle destRec = new Rectangle(pixelX, pixelY, camera.TileWidth, camera.TileHeight);
                Color color = obj.IsVisible ? obj.FgColor : new Color(40, 40, 40, 255);

                Raylib.DrawTexturePro(atlas, srcRec, destRec, Vector2.Zero, 0.0f, color);
            }
        }

        foreach (Entity entity in entities)
        {
            int sx = entity.X - camera.X;
            int sy = entity.Y - camera.Y;

            if (sx < 0 || sx >= cols || sy < 0 || sy >= rows) continue;

            int pixelX = sx * camera.TileWidth + viewOffsetX;
            int pixelY = sy * camera.TileHeight + viewOffsetY;

            if (!tileMap.GetFloor(entity.X, entity.Y).IsVisible) continue;

            Raylib.DrawRectangle(pixelX, pixelY, camera.TileWidth, camera.TileHeight, Color.Black);

            Rectangle srcRect = new Rectangle(
                entity.Glyph % AtlasColumns * cellWidth,
                entity.Glyph / AtlasColumns * cellHeight,
                cellWidth,
                cellHeight
            );

            Rectangle destRec = new Rectangle(pixelX, pixelY, camera.TileWidth, camera.TileHeight);
            Raylib.DrawTexturePro(atlas, srcRect, destRec, Vector2.Zero, 0.0f, entity.FgColor);
        }
    }

    public void LoadAtlas(String filePath)
    {
        Image img = Raylib.LoadImage(filePath);
        Raylib.ImageColorReplace(ref img, Color.Black, Color.Blank);

        atlas = Raylib.LoadTextureFromImage(img);
        Raylib.SetTextureFilter(atlas, TextureFilter.Point);
        Raylib.UnloadImage(img);

        cellWidth = atlas.Width / AtlasColumns;
        cellHeight = atlas.Height / AtlasRows;

        SetTileHeight(TileSize);

        TileWidth = (int)MathF.Round(TileHeight * (cellWidth / (float)cellHeight));
    }

    public void SetTileHeight(int tileHeight)
    {
        tileHeight = Math.Clamp(tileHeight, 16, 64);
        TileHeight = tileHeight;
        TileSize = tileHeight;
        TileWidth = (int)MathF.Round(tileHeight * (cellWidth / (float)cellHeight));
    }
}
