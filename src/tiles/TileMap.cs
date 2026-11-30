using Raylib_cs;
using zombieroad.src.entities;
using zombieroad.src.systems;

namespace zombieroad.src.tiles;

public class TileMap
{
    private Tile[][] floor = [];
    private Tile?[][] objects = [];

    public int Height => floor.Length;
    public int Width => floor.Length > 0 && floor[0] is not null ? floor[0].Length : 0;

    // Is this cell part of the generated/loaded world?
    public bool InBounds(int x, int y) => x >= 0 && y >= 0 && y < Height && x < Width;

    public Tile GetFloor(int x, int y) => floor[y][x];
    public Tile? GetObject(int x, int y) => objects[y][x];
    public void SetObject(int x, int y, Tile? tile) => objects[y][x] = tile;

    public Tile GetTop(int x, int y) => GetObject(x, y) ?? GetFloor(x, y);
    public bool IsIndoors(int x, int y) => GetTop(x, y).IsIndoors;
    public bool BlocksMovement(int x, int y) => GetTop(x, y).BlocksMovement;
    public bool BlocksVision(int x, int y) => GetTop(x, y).BlocksVision;

    // Stamps the image onto the map with its top-left corner at (offsetX, offsetY)
    public void GenerateMapFromImage(String filepath,
                                     List<Entity> entities,
                                     Player player,
                                     EventLog eventLog,
                                     int offsetX = 0,
                                     int offsetY = 0)
    {
        Image img = Raylib.LoadImage(filepath);
        floor = new Tile[offsetY + img.Height][];
        objects = new Tile?[offsetY + img.Height][];

        for (int y = 0; y < floor.Length; y++)
        {
            floor[y] = new Tile[offsetX + img.Width];
            objects[y] = new Tile?[offsetX + img.Width];

            for (int x = 0; x < floor[y].Length; x++) floor[y][x] = new FloorTile(false);
        }

        for (int iy = 0; iy < img.Height; iy++)
        {
            for (int ix = 0; ix < img.Width; ix++)
            {
                int x = ix + offsetX;
                int y = iy + offsetY;
                Color pixel = Raylib.GetImageColor(img, ix, iy);

                if (pixel.Equals(Color.Black)) SetObject(x, y, new WallTile());
                if (pixel.Equals(Color.Brown)) SetObject(x, y, new DoorTile(false));
                if (pixel.Equals(Color.Gray)) SetObject(x, y, new FloorTile(true));
                if (pixel.Equals(Color.Red))
                {
                    WindowTile windowTile = new WindowTile(false);
                    WindowTile? neighbor = null;

                    if (ix > 0 && GetObject(x - 1, y) is WindowTile leftWin) neighbor = leftWin;
                    else if (iy > 0 && GetObject(x, y - 1) is WindowTile topWin) neighbor = topWin;

                    if (neighbor != null)
                    {
                        neighbor.WindowGroup ??= new List<WindowTile> { neighbor };
                        neighbor.WindowGroup.Add(windowTile);
                        windowTile.WindowGroup = neighbor.WindowGroup;
                    }

                    SetObject(x, y, windowTile);
                }
                if (pixel.Equals(Color.Blue))
                {
                    player.SetX(x);
                    player.SetY(y);
                }
                if (pixel.Equals(Color.Green))
                {
                    Zombie zombie = new Zombie("Zombie", 100, x, y, eventLog);
                    entities.Add(zombie);
                }
            }
        }

        Raylib.UnloadImage(img);

        IndoorizeSpawnCells(entities);
        RevealBuildingExteriors(offsetX, offsetY, img.Width, img.Height);
    }

    private static readonly (int dx, int dy)[] dirs = { (0, -1), (0, 1), (-1, 0), (1, 0) };

    // Spawn pixels carry no floor info, so adopt the indoor floor of an adjacent room tile
    private void IndoorizeSpawnCells(List<Entity> entities)
    {
        foreach (Entity e in entities)
        {
            foreach (var (dx, dy) in dirs)
            {
                int nx = e.X + dx;
                int ny = e.Y + dy;

                if (InBounds(nx, ny) && GetObject(nx, ny) is FloorTile { IsIndoors: true })
                {
                    SetObject(e.X, e.Y, new FloorTile(true));
                    break;
                }
            }
        }
    }

    private void RevealBuildingExteriors(int startX, int startY, int w, int h)
    {
        for (int y = startY; y < startY + h; y++)
        {
            for (int x = startX; x < startX + w; x++)
            {
                Tile? obj = GetObject(x, y);
                if (obj is null || obj is FloorTile) continue;

                foreach (var (dx, dy) in dirs)
                {
                    int nx = x + dx;
                    int ny = y + dy;

                    if (!InBounds(nx, ny) || GetObject(nx, ny) is not null) continue;

                    if (!GetFloor(nx, ny).IsIndoors)
                    {
                        obj.IsExplored = true;
                        break;
                    }
                }
            }
        }
    }
}
