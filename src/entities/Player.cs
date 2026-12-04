using Raylib_cs;
using zombieroad.src.systems;
using zombieroad.src.tiles;

namespace zombieroad.src.entities;

public class Player : Entity
{
    public enum PlayerMode
    {
        NormalMode,
        InteractMode,
        PeekMode,
        PlayerModeCount
    }
    public PlayerMode Mode { get; set; } = PlayerMode.NormalMode;

    private WindowTile? peekedWindow;

    public Player(String name, int health, int x, int y, EventLog eventLog)
        : base(name, health, x, y, eventLog)
    {
        Glyph = 1;
        FgColor = Color.SkyBlue;
    }

    // Movement needs to be reworked later with custom delay and stuff
    public bool HandleInput(TileMap tileMap, List<Entity> entities)
    {
        KeyboardKey keyPressed = (KeyboardKey)Raylib.GetKeyPressed();

        // Turn skip
        if (Raylib.IsKeyPressedRepeat(KeyboardKey.Period) ||
            keyPressed == KeyboardKey.Period) return true;

        if (keyPressed == KeyboardKey.Escape && !Mode.Equals(PlayerMode.NormalMode))
        {
            Mode = PlayerMode.NormalMode;
            return false;
        }
        if (keyPressed == KeyboardKey.Space)
        {
            Mode = PlayerMode.InteractMode;
            return false;
        }
        if (keyPressed == KeyboardKey.P)
        {
            Mode = PlayerMode.PeekMode;
            return false;
        }

        bool up = Raylib.IsKeyDown(KeyboardKey.W);
        bool down = Raylib.IsKeyDown(KeyboardKey.S);
        bool left = Raylib.IsKeyDown(KeyboardKey.A);
        bool right = Raylib.IsKeyDown(KeyboardKey.D);

        bool moveRequested =
            Raylib.IsKeyPressed(KeyboardKey.A) || Raylib.IsKeyPressedRepeat(KeyboardKey.A) ||
            Raylib.IsKeyPressed(KeyboardKey.D) || Raylib.IsKeyPressedRepeat(KeyboardKey.D) ||
            Raylib.IsKeyPressed(KeyboardKey.W) || Raylib.IsKeyPressedRepeat(KeyboardKey.W) ||
            Raylib.IsKeyPressed(KeyboardKey.S) || Raylib.IsKeyPressedRepeat(KeyboardKey.S);

        int dx = (right ? 1 : 0) - (left ? 1 : 0);
        int dy = (down ? 1 : 0) - (up ? 1 : 0);

        if (dx == 0 && dy == 0 || !moveRequested) return false;

        switch (Mode)
        {
            case PlayerMode.NormalMode:
                if (!ValidMove(tileMap, entities, dx, dy))
                {
                    int tx = X + dx;
                    int ty = Y + dy;
                    if (!tileMap.InBounds(tx, ty)) return false;
                    if (tileMap.GetObject(tx, ty) is WindowTile) return false; // No bump interacting windows

                    bool interacted = TryInteract(tileMap, entities, dx, dy);
                    if (interacted) EndPeek();

                    return interacted;
                }

                EndPeek();

                X += dx;
                Y += dy;

                EventLog.Add(
                    MessageKey.PlayerMove,
                    EventType.Movement,
                    EventImportance.Trivial,
                    ("direction", GetDirectionName(dx, dy)));

                return true;

            case PlayerMode.InteractMode:
                Mode = PlayerMode.NormalMode;

                bool done = TryInteract(tileMap, entities, dx, dy);
                if (done) EndPeek();

                return done;

            case PlayerMode.PeekMode:
                Mode = PlayerMode.NormalMode;
                return TryPeek(tileMap, dx, dy);

            default:
                return false;
        }
    }

    private bool ValidMove(TileMap tileMap, List<Entity> entities, int dx, int dy)
    {
        int tx = X + dx;
        int ty = Y + dy;

        if (!tileMap.InBounds(tx, ty)) return false;

        foreach (Entity entity in entities)
        {
            if (entity.X == tx && entity.Y == ty)
            {
                return false;
            }
        }

        return !tileMap.BlocksMovement(tx, ty);
    }

    private bool TryPeek(TileMap tileMap, int dx, int dy)
    {
        if (!tileMap.GetObject(X, Y)?.IsIndoors ?? true) return false;
        if (!tileMap.InBounds(X + dx, Y + dy)) return false;

        Tile? target = tileMap.GetObject(X + dx, Y + dy);

        if (target is not WindowTile window || window.BlindsOpen) return false;

        EndPeek();
        window.SetPeeking(true);
        peekedWindow = window;

        return true;
    }

    private void EndPeek()
    {
        peekedWindow?.SetPeeking(false);
        peekedWindow = null;
    }

    private bool TryInteract(TileMap tileMap, List<Entity> entities, int dx, int dy)
    {
        if (!tileMap.InBounds(X + dx, Y + dy)) return false;

        Tile? targetTile = tileMap.GetObject(X + dx, Y + dy);
        if (targetTile is null) return false;

        return targetTile.Interact(tileMap, entities, this, X + dx, Y + dy);
    }

    private static string GetDirectionName(int dx, int dy) => (dx, dy) switch
    {
        (0, -1)  => "north",
        (0, 1)   => "south",
        (-1, 0)  => "west",
        (1, 0)   => "east",
        (-1, -1) => "northwest",
        (1, -1)  => "northeast",
        (-1, 1)  => "southwest",
        (1, 1)   => "southeast",
        _ => "somewhere"
    };

    public void SetX(int x)
    {
        X = x;
    }

    public void SetY(int y)
    {
        Y = y;
    }
}
