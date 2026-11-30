namespace zombieroad.src.rendering;

public class Camera
{
    public int X { get; set; }
    public int Y { get; set; }

    public int TileWidth { get; set; }
    public int TileHeight { get; set; }

    public int Zoom { get; set; } = 1;

    public Camera(int x, int y, int tileWidth, int tileHeight)
    {
        X = x;
        Y = y;
        TileWidth = tileWidth;
        TileHeight = tileHeight;
    }

    public void CenterOnPosition(int x, int y, int screenWidth, int screenHeight)
    {
        int cols = screenWidth / TileWidth;
        int rows = screenHeight / TileHeight;

        X = x - cols / 2;
        Y = y - rows / 2;
    }
}
