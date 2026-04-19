namespace Matchmaker.Models.Interfaces;

public interface IIncomingQueueStore
{
    void Add(IEnumerable<QueueEntry> players);
    void AddDefaultRandom(int count, int minRating, int maxRating);
    void AddGaussianRandom(int count, int minRating, int maxRating);
    IReadOnlyList<QueueEntry> DrainAll();
    int Count { get; }
}