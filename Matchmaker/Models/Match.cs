namespace Matchmaker.Models;

public sealed class Match
{
    public Guid Id { get; init; }
    public IReadOnlyList<QueueEntry> Players { get; init; } = [];
    public DateTime CreatedAtUtc { get; init; }
}