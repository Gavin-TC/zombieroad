using Raylib_cs;
using System.Text;
using zombieroad.src.systems;
using zombieroad.src.tiles;

namespace zombieroad.src.entities;

public class Zombie : Entity
{
    enum State
    {
        Idle,
        Wander,
        Pursue,
        Attack,
        StatesCount
    };
    private State state = State.Idle;

    private float wanderChance = 0.16f; // Chance to wander from idle
    private int defDetectionRange = 15;
    private int detectionRange = 15;

    private int attackDamage = 15;

    private int moveCost = 100;
    private int energy = 0;
    private int energyAcc = 75;

    private int ticks = 0;
    private int memoryTicks = 15;

    private int lastKnownPlayerX = -1;
    private int lastKnownPlayerY = -1;

    // Player position the zombie failed to path to, retried once the player moves
    private int blockedX = -1;
    private int blockedY = -1;

    public Zombie(String name, int health, int x, int y, EventLog eventLog)
        : base(name, health, x, y, eventLog)
    {
        Glyph = 2;
        FgColor = Color.Green;
    }

    public override void Update(TileMap map, List<Entity> entities, Player player)
    {
        energy += energyAcc;
        if (!(energy >= moveCost)) return;
        PerformAction(map, entities, player);
        energy -= moveCost;
    }

    private void PerformAction(TileMap map, List<Entity> entities, Player player)
    {
        Tile tile = map.GetFloor(X, Y);
        int playerDist = Math.Abs(X - player.X) + Math.Abs(Y - player.Y);
        int attackDist = Math.Max(Math.Abs(X - player.X), Math.Abs(Y - player.Y));
        bool targetBlocked = player.X == blockedX && player.Y == blockedY;

        if (attackDist == 1)
        {
            state = State.Attack;
        }
        else if (playerDist <= detectionRange && tile.IsVisible && !targetBlocked)
        {
            state = State.Pursue;
            ticks = 0;
            lastKnownPlayerX = player.X;
            lastKnownPlayerY = player.Y;
        }
        else if (state == State.Pursue && ticks < memoryTicks)
        {
        }
        else if (state != State.Wander)
        {
            state = State.Idle;
        }

        switch (state)
        {
            case State.Idle:
                float wanderRoll = (float)Random.Shared.NextDouble();
                float variance = (float)Random.Shared.Next(-2, 3) / 100;

                if (wanderRoll <= wanderChance + variance) state = State.Wander;

                ticks = 0;

                break;

            case State.Wander: // Wanders to a surrounding tile
                (int dx, int dy) = Pathfinding.Dirs[Random.Shared.Next(Pathfinding.Dirs.Length)];
                int goalX = X + dx;
                int goalY = Y + dy;

                (int x, int y)? wTarget = Pathfinding.FindNextStepGbfs(map, entities, X, Y, goalX, goalY);

                if (wTarget == null) break;

                bool isOccupied = entities.Any(e => e.X == wTarget.Value.x && e.Y == wTarget.Value.y) ||
                                  (player.X == wTarget.Value.x && player.Y == wTarget.Value.y);

                if (!isOccupied) (X, Y) = wTarget.Value;

                state = State.Idle;
                break;

            case State.Pursue:
                (int x, int y)? pTarget = Pathfinding.FindNextStepGbfs(
                    map,
                    entities,
                    X,
                    Y,
                    lastKnownPlayerX,
                    lastKnownPlayerY
                );

                if (pTarget == null)
                {
                    blockedX = lastKnownPlayerX;
                    blockedY = lastKnownPlayerY;
                    state = State.Wander;
                    break;
                }

                if ((player.X, player.Y) == pTarget.Value)
                {
                    state = State.Attack;
                }
                else
                {
                    (X, Y) = pTarget.Value;
                }

                break;

            case State.Attack:
                detectionRange = defDetectionRange;
                player.Damage(attackDamage);
                break;
        }

        ticks++;
    }
}