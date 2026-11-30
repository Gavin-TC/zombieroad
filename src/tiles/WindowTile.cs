using Raylib_cs;
using zombieroad.src.entities;

namespace zombieroad.src.tiles;

public class WindowTile : Tile
{
    private const byte OpenedGlyph = 176;
    private const byte PeekedGlyph = 177;
    private const byte ClosedGlyph = 178;

    public bool BlindsOpen { get; set; }
    public bool IsPeeked { get; private set; }
    public List<WindowTile>? WindowGroup { get; set; }

    public WindowTile(bool blindsOpen) : base(178, Color.White, Color.Black, 100, true, true, true, true, true)
    {
        SetBlindsState(blindsOpen);
    }

    private void SetBlindsState(bool open)
    {
        IsPeeked = false;

        if (open)
        {
            Glyph = OpenedGlyph;
            BlindsOpen = true;
            BlocksVision = false;
            BlocksLight = false;
        }
        else
        {
            Glyph = ClosedGlyph;
            BlindsOpen = false;
            BlocksVision = true;
            BlocksLight = true;
        }
    }

    public void SetPeeking(bool peeking)
    {
        if (BlindsOpen) return; // Nothing to peek through

        IsPeeked = peeking;
        BlocksVision = !peeking; // blocksLight stays true, the blinds are still closed

        if (IsPeeked)
        {
            Glyph = PeekedGlyph;
        }
        else
        {
            Glyph = BlindsOpen ? OpenedGlyph : ClosedGlyph;
        }
    }

    public override bool Interact(TileMap map, List<Entity> entities, Entity interactor, int x, int y)
    {
        // Only allow window interaction if player is on an indoor tile
        // (stops player from opening windows from outside)
        if (!map.IsIndoors(interactor.X, interactor.Y)) return false;

        if (WindowGroup != null)
        {
            bool targetState = !BlindsOpen;

            foreach (WindowTile w in WindowGroup)
            {
                w.SetBlindsState(targetState);
            }
        }
        else
        {
            SetBlindsState(!BlindsOpen);
        }

        return true;
    }
}
