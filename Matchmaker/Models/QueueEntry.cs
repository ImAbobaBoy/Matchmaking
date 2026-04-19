using System.Threading;

namespace Matchmaker.Models;

public enum QueueEntryStatus
{
    Waiting = 0,
    Reserved = 1,
    Matched = 2
}

public class QueueEntry
{
    private const int LongWaitingThresholdSeconds = 30;
    private int _status = (int)QueueEntryStatus.Waiting;

    public Guid Id { get; set; }
    public int Rating { get; set; }
    public DateTime EnqueuedAtUtc { get; set; }

    public QueueEntryStatus Status => (QueueEntryStatus)_status;

    public bool TryReserve()
    {
        return Interlocked.CompareExchange(
            ref _status,
            (int)QueueEntryStatus.Reserved,
            (int)QueueEntryStatus.Waiting) == (int)QueueEntryStatus.Waiting;
    }

    public bool TryMarkMatched()
    {
        return Interlocked.CompareExchange(
            ref _status,
            (int)QueueEntryStatus.Matched,
            (int)QueueEntryStatus.Reserved) == (int)QueueEntryStatus.Reserved;
    }

    public bool TryRelease()
    {
        return Interlocked.CompareExchange(
            ref _status,
            (int)QueueEntryStatus.Waiting,
            (int)QueueEntryStatus.Reserved) == (int)QueueEntryStatus.Reserved;
    }
    
    public bool IsWaiting()
    {
        return Volatile.Read(ref _status) == (int)QueueEntryStatus.Waiting;
    }
    
    public bool IsLongWaiting()
    {
        return DateTime.UtcNow - EnqueuedAtUtc >= TimeSpan.FromSeconds(LongWaitingThresholdSeconds);
    }
}