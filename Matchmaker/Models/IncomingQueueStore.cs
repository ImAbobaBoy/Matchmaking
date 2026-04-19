using Matchmaker.Models.Interfaces;

namespace Matchmaker.Models;

public sealed class IncomingQueueStore : IIncomingQueueStore
{
    private readonly List<QueueEntry> _players = [];
    private readonly object _sync = new();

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

    public void Add(IEnumerable<QueueEntry> players)
    {
        lock (_sync)
        {
            _players.AddRange(players);
        }
    }

    public void AddDefaultRandom(int count, int minRating, int maxRating)
    {
        var now = DateTime.UtcNow;
        var newPlayers = new List<QueueEntry>(count);

        for (var i = 0; i < count; i++)
        {
            newPlayers.Add(new QueueEntry
            {
                Id = Guid.NewGuid(),
                Rating = Random.Shared.Next(minRating, maxRating + 1),
                EnqueuedAtUtc = now
            });
        }

        Add(newPlayers);
    }
    
    public void AddGaussianRandom(int count, int minRating, int maxRating)
    {
        var now = DateTime.UtcNow;
        var newPlayers = new List<QueueEntry>(count);

        var mean = (minRating + maxRating) / 2.0;
        var stdDev = (maxRating - minRating) / 6.0;

        for (var i = 0; i < count; i++)
        {
            var rating = (int)Math.Round(NextGaussian(mean, stdDev));
            rating = Math.Clamp(rating, minRating, maxRating);

            newPlayers.Add(new QueueEntry
            {
                Id = Guid.NewGuid(),
                Rating = rating,
                EnqueuedAtUtc = now
            });
        }

        Add(newPlayers);
    }

    public IReadOnlyList<QueueEntry> DrainAll()
    {
        lock (_sync)
        {
            if (_players.Count == 0)
            {
                return [];
            }

            var drainedPlayers = _players.ToList();
            _players.Clear();

            return drainedPlayers;
        }
    }
    
    private static double NextGaussian(double mean, double stdDev)
    {
        var u1 = 1.0 - Random.Shared.NextDouble();
        var u2 = 1.0 - Random.Shared.NextDouble();

        var randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) *
                            Math.Sin(2.0 * Math.PI * u2);

        return mean + stdDev * randStdNormal;
    }
}