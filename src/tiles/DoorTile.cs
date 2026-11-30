using Raylib_cs;
using zombieroad.src.entities;

namespace zombieroad.src.tiles;

public class DoorTile : Tile
{
    private const byte OpenedGlyph = 239;
    private const byte ClosedGlyph = (byte)'=';
    private bool isOpen { get; set; }
    private bool isLocked { get; set; }
    private bool isBlocked { get; set; } // Is the door currently blocked, i.e. boarded

    public DoorTile(bool isOpen = false, bool isLocked = false, bool isBlocked = false)
        : base(isOpen ? OpenedGlyph : ClosedGlyph, Color.Brown, Color.Black, 100, true, true, !isOpen, true, true)
    {
        SetOpenState(isOpen);
        this.isLocked = isLocked;
        this.isBlocked = isBlocked;
    }

    private void SetOpenState(bool open)
    {
        if (open)
        {
            Glyph = OpenedGlyph;
            isOpen = true;
            BlocksVision = false;
            BlocksMovement = false;
            BlocksLight = false;
        }
        else
        {
            Glyph = ClosedGlyph;
            isOpen = false;
            BlocksVision = true;
            BlocksMovement = true;
            BlocksLight = true;
        }
    }

    public override bool Interact(TileMap map, List<Entity> entities, Entity interactor, int x, int y)
    {
        bool isOccupied = entities.Any(e => e.X == x && e.Y == y && e != interactor);

        if (isBlocked || isOccupied) return false;

        if (isLocked)
        {
            isLocked = false;

            return true;
        }

        SetOpenState(!isOpen);

        return true;
    }

    public bool GetIsBlocked()
    {
        return isBlocked;
    }
}

