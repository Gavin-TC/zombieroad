using Raylib_cs;

namespace zombieroad.src.systems;

public enum EventType
{
    Movement,
    Combat,
    Misc,
    System,
    EventTypeCount,
}

public enum EventImportance
{
    Trivial,   // footsteps, ambient
    Normal,
    Important, // damage taken, death
    EventImportanceCount,
}

public enum MessageKey
{
    PlayerMove,
    PlayerBump,
    PlayerHitEnemy,
    PlayerMissEnemy,
    PlayerOpensDoor,
    PlayerClosesDoor,
    EnemyHitPlayer,
    EnemyMissPlayer,
    EnemyDies,
    EnemyOpensDoor,
    EnemyClosesDoor,
    PickupItem,
    HearGrowl,
    MessageKeyCount
}

public readonly record struct LogEntry(
    EventType Type,
    EventImportance Importance,
    string Message,
    int Turn,
    int Count = 1)
{
    public string DisplayText => Count > 1 ? $"{Message} (x{Count})" : Message;
}

public static class MessageCatalog
{
    private static readonly Random rng = new();

    private static readonly Dictionary<MessageKey, string[]> templates = new()
    {
        [MessageKey.PlayerMove]       = ["You move {direction}"],
        [MessageKey.PlayerBump]       = ["You bump into the wall"],
        [MessageKey.PlayerHitEnemy]   = ["You hit {target} for {damage}"],
        [MessageKey.PlayerMissEnemy]  = ["You miss {target}"],
        [MessageKey.PlayerOpensDoor]  = ["You open the door"],
        [MessageKey.PlayerClosesDoor] = ["You close the door"],
        [MessageKey.EnemyHitPlayer]   = ["{Actor} hits you for {damage}"],
        [MessageKey.EnemyDies]        = ["{Actor} collapses"],
        [MessageKey.EnemyOpensDoor]   = ["You hear a door open"],
        [MessageKey.EnemyClosesDoor]  = ["You hear a door close"],
        [MessageKey.PickupItem]       = ["You pickup {item}"],
        [MessageKey.HearGrowl]        = ["You hear a nearby growl"],
    };

    public static string Format(MessageKey key, IReadOnlyDictionary<string, object>? args = null)
    {
        var options = templates[key];
        var template = options[rng.Next(options.Length)];

        if (args is null) return template;

        foreach (var (name, value) in args)
            template = template.Replace("{" + name + "}", value.ToString());

        return Capitalize(template);
    }

    private static string Capitalize(string s)
    {
        return s.Length == 0 ? s : char.ToUpper(s[0]) + s[1..];
    }
}


public class EventLog
{
    private readonly List<LogEntry> entries = new();
    private readonly int capacity;

    public int CurrentTurn { get; set; }

    public event Action<LogEntry>? EntryAdded;
    public event Action<LogEntry>? EntryUpdated;

    public EventLog(int capacity = 256)
    {
        this.capacity = capacity;
    }

    public IReadOnlyList<LogEntry> Entries => entries;

    public void Add(string message,
                    EventType type = EventType.Misc,
                    EventImportance importance = EventImportance.Normal)
    {
        if (entries.Count > 0) // Combine same consecutive logs
        {
            var last = entries[^1];
            if (last.Turn == CurrentTurn && last.Type == type && last.Message == message)
            {
                LogEntry merged = last with { Count = last.Count + 1 };

                entries[^1] = merged;
                EntryUpdated?.Invoke(merged);

                return;
            }
        }

        var entry = new LogEntry(type, importance, message, CurrentTurn);

        entries.Add(entry);
        if (entries.Count > capacity)
            entries.RemoveAt(0);

        EntryAdded?.Invoke(entry);
    }

    public void Add(MessageKey key,
                    EventType type = EventType.Misc,
                    EventImportance importance = EventImportance.Normal,
                    params (string name, object value)[] args)
    {
        var dict = args.ToDictionary(a => a.name, a => a.value);
        Add(MessageCatalog.Format(key, dict), type, importance);
    }

    public IEnumerable<LogEntry> Recent(int count, EventType? filter = null)
    {
        var source = filter is null ? entries : entries.Where(e => e.Type == filter);
        return source.TakeLast(count);
    }
}

public sealed class EventLogView : IDisposable
{
    private readonly EventLog log;
    private LogEntry[] visibleEntries = [];
    private bool needsRefresh = true;
    private int previousLineCount = -1;

    public EventLogView(EventLog log)
    {
        this.log = log;
        log.EntryAdded += OnEntryChanged;
        log.EntryUpdated += OnEntryChanged;
    }

    private void OnEntryChanged(LogEntry entry)
    {
        needsRefresh = true;
    }

    public void Draw(int x, int y, int width, int height)
    {
        const int fontSize = 18;
        const int lineHeight = 24;
        const int padding = 8;

        int lineCount = Math.Max(0, (height - padding * 2) / lineHeight);

        if (needsRefresh || lineCount != previousLineCount)
        {
            visibleEntries = log.Recent(lineCount).ToArray();
            previousLineCount = lineCount;
            needsRefresh = false;
        }

        Raylib.BeginScissorMode(x, y, width, height);

        for (int i = 0; i < visibleEntries.Length; i++)
        {
            Raylib.DrawText(
                visibleEntries[i].DisplayText,
                x + padding,
                y + padding + i * lineHeight,
                fontSize,
                Color.White);
        }

        Raylib.EndScissorMode();
    }

    public void Dispose()
    {
        log.EntryAdded -= OnEntryChanged;
        log.EntryUpdated -= OnEntryChanged;
    }
}