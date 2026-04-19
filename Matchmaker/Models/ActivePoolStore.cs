using Matchmaker.Models.Interfaces;

namespace Matchmaker.Models;

public sealed class ActivePoolStore : IActivePoolStore
{
    private readonly object _sync = new();
    private readonly List<QueueEntry> _players = [];
    private QueueEntry[] _snapshot = [];

    public int Count
    {
        get
        {
            lock (_sync)
            {
                return _players.Count;
            }
        }
    }

    public QueueEntry[] GetSnapshot()
    {
        return _snapshot;
    }

    public void MergeIncoming(IReadOnlyList<QueueEntry> newPlayers)
    {
        if (newPlayers.Count == 0)
        {
            return;
        }

        lock (_sync)
        {
            _players.AddRange(newPlayers);
            _snapshot = _players.ToArray();
        }
    }

    public void CleanupMatched()
    {
        lock (_sync)
        {
            _players.RemoveAll(x => x.Status == QueueEntryStatus.Matched);
            _snapshot = _players.ToArray();
        }
    }
}