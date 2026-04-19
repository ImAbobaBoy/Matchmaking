namespace Matchmaker.Models.Interfaces;

public interface IActivePoolStore
{
    QueueEntry[] GetSnapshot();
    void MergeIncoming(IReadOnlyList<QueueEntry> newPlayers);
    void CleanupMatched();
    int Count { get; }
}