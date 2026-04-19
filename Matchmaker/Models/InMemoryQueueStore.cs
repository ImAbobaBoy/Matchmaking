using Matchmaker.Models.Interfaces;

namespace Matchmaker.Models;

public sealed class InMemoryQueueStore : IQueueStore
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

    public void FillRandom(int count, int minRating, int maxRating)
    {
        var newPlayers = new List<QueueEntry>(count);

        lock (_sync)
        {
            for (var i = 0; i < count; i++)
            {
                newPlayers.Add(new QueueEntry
                {
                    Id = Guid.NewGuid(),
                    Rating = Random.Shared.Next(minRating, maxRating + 1)
                });
            }

            _players.AddRange(newPlayers);
        }
    }

    public IReadOnlyList<QueueEntry> GetAll()
    {
        lock (_sync)
        {
            return _players.ToList();
        }
    }
    
    public bool TryTakePlayers(int count, out IReadOnlyList<QueueEntry> players)
    {
        lock (_sync)
        {
            if (_players.Count < count)
            {
                players = [];
                return false;
            }

            var resultList = new List<QueueEntry>();
            var firstPlayer = _players[0];
            _players.RemoveAt(0);
            resultList.Add(firstPlayer);
            var firstPlayerRating = firstPlayer.Rating;
            const int ratingDev = 100;
            var iteration = 1;
            while (resultList.Count < count)
            {
                for (var i = 0; i < _players.Count; i++)
                {
                    if (_players[i].Rating >= firstPlayerRating - ratingDev * iteration
                        && _players[i].Rating <= firstPlayerRating + ratingDev * iteration)
                    {
                        resultList.Add(_players[i]);
                        _players.RemoveAt(i);
                        i--;
                    }
            
                    if (resultList.Count >= count)
                    {
                        break;
                    } 
                }
                
                if (resultList.Count >= count)
                {
                    break;
                }
                iteration++;
            }
            
            players = resultList;
            
            // players = _players.Take(count).ToList();
            // _players.RemoveRange(0, count);

            return true;
        }
    }
}