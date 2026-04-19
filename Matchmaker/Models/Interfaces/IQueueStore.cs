namespace Matchmaker.Models.Interfaces;

public interface IQueueStore
{
    void FillRandom(int count, int minRating, int maxRating);
    IReadOnlyList<QueueEntry> GetAll();
    int Count { get; }
    bool TryTakePlayers(int count, out IReadOnlyList<QueueEntry> players);
}