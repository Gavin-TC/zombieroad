using Raylib_cs;
using zombieroad.src.entities;

namespace zombieroad.src.tiles;

public class Tile
{
    public byte Glyph;
    public Color FgColor;
    public Color BgColor;

    public int Health = 100;
    public Func<Tile?>? Debris { get; set; }   // Optional tile that replaces the current one after destruction
    public Func<Entity?>? Drop { get; set; }   // Optional entity/tile that replaces the current tile after destruction

    public bool IsDestructible { get; set; } = true;
    public bool IsIndoors { get; set; }
    public bool IsVisible { get; set; } = false;
    public bool IsExplored { get; set; } = false; // Has the player seen this tile before
    public bool BlocksMovement { get; set; }
    public bool BlocksVision { get; set; }
    public bool BlocksLight { get; set; }

    public Tile(
        byte glyph,
        Color fgColor,
        Color bgColor,
        int health,
        bool isDestructible,
        bool isIndoors,
        bool blocksMovement,
        bool blocksVision,
        bool blocksLight
    )
    {
        Glyph = glyph;
        FgColor = fgColor;
        BgColor = bgColor;

        Health = health;

        IsDestructible = isDestructible;
        IsIndoors = isIndoors;
        BlocksMovement = blocksMovement;
        BlocksVision = blocksVision;
        BlocksLight = blocksLight;
    }

    public virtual bool Interact(TileMap map, List<Entity> entities, Entity interactor, int x, int y)
    {
        return false;
    }

    public virtual bool Damage(TileMap map, int x, int y, int damage)
    {
        if (!IsDestructible) return false;

        Health = Math.Max(Health - damage, 0);

        if (Health == 0) Destroy(map, x, y);
        else OnDamaged();

        return true;
    }

    protected virtual void OnDamaged() { }

    protected virtual void Destroy(TileMap map, int x, int y)
    {
        map.SetObject(x, y, Debris?.Invoke());
    }

    public virtual void SetIsIndoors(bool isIndoors)
    {
        IsIndoors = isIndoors;
    }

    public virtual void SetBlocksMovement(bool blocksMovement)
    {
        BlocksMovement = blocksMovement;
    }

    public virtual void SetBlocksVision(bool blocksVision)
    {
        BlocksVision = blocksVision;
    }

    public virtual void SetBlocksLight(bool blocksLight)
    {
        BlocksLight = blocksLight;
    }
};
