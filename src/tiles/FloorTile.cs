using Raylib_cs;

namespace zombieroad.src.tiles;

public class FloorTile : Tile
{
    private static readonly Random random = new Random();
    private static readonly byte[] glyphs = { (byte)' ', (byte)',', (byte)'.', (byte)'`' };
    private static readonly int grassChance = 45;

    public FloorTile(bool isIndoors) : base((byte)' ', Color.White, Color.Black, 100, !isIndoors, isIndoors, false, false, false)
    {
        SetIsIndoors(isIndoors);
    }

    public override void SetIsIndoors(bool isIndoors)
    {
        base.SetIsIndoors(isIndoors);

        IsExplored = !isIndoors;

        int change = (int)random.NextInt64(0, 100);
        int idx = (int)random.NextInt64(0, glyphs.Length);

        if (change <= 100 - grassChance) idx = 0;

        Glyph = isIndoors ? glyphs[0] : glyphs[idx];

        FgColor = isIndoors ? Color.Blank : Color.Green;
        BgColor = isIndoors ? Color.Black : Color.DarkGreen;
    }
}
