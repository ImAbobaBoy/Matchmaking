namespace Matchmaker.Models.Interfaces;

public interface IMatchStore
{
    void Add(Match match);
    IReadOnlyList<Match> GetAll();
    int Count { get; }
}