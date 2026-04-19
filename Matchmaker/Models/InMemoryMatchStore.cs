using Matchmaker.Models.Interfaces;

namespace Matchmaker.Models;

public sealed class InMemoryMatchStore : IMatchStore
{
    private readonly List<Match> _matches = [];
    private readonly object _sync = new();

    public int Count
    {
        get
        {
            lock (_sync)
            {
                return _matches.Count;
            }
        }
    }

    public void Add(Match match)
    {
        lock (_sync)
        {
            _matches.Add(match);
        }
    }

    public IReadOnlyList<Match> GetAll()
    {
        lock (_sync)
        {
            return _matches.ToList();
        }
    }
}