using Raylib_cs;
using zombieroad.src.systems;
using zombieroad.src.tiles;

namespace zombieroad.src.entities;

public class Entity
{
    public String Name { get; set; }
    public byte Glyph { get; set; }
    public Color FgColor { get; set; }
    public int Health { get; set; }

    public int X { get; set; }
    public int Y { get; set; }

    public readonly EventLog EventLog;

    public Entity(String name, byte glyph, Color fgColor, int health, int x, int y, EventLog eventLog)
    {
        Name = name;
        Health = health;
        Glyph = glyph;
        FgColor = fgColor;

        X = x;
        Y = y;

        EventLog = eventLog;
    }

    public Entity(String name, int health, int x, int y, EventLog eventLog)
    {
        Name = name;
        Health = health;
        FgColor = Color.White;

        X = x;
        Y = y;

        EventLog = eventLog;
    }

    public virtual void Update(TileMap map, List<Entity> entities, Player player)
    {
    }

    public virtual void Damage(int damage)
    {
        Health = Math.Max(Health - damage, 0);

        if (Health == 0) Console.WriteLine($"{Name} died");
    }
}
