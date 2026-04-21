using Matchmaker.Models.Interfaces;

namespace Matchmaker.Models;

public sealed class WorkerStateStore : IWorkerStateStore
{
    private readonly object _sync = new();

    private bool _matchmakingEnabled;
    private bool _fillQueueEnabled;
    private int _targetMatchmakingWorkersCount = 1;
    
    // TODO убрать хардкод
    private const int MaxMatchmakingWorkersCount = 25;

    public bool MatchmakingEnabled
    {
        get
        {
            lock (_sync)
            {
                return _matchmakingEnabled;
            }
        }
    }
    
    public bool FillQueueEnabled
    {
        get
        {
            lock (_sync)
            {
                return _fillQueueEnabled;
            }
        }
    }

    public int TargetMatchmakingWorkersCount
    {
        get
        {
            lock (_sync)
            {
                return _targetMatchmakingWorkersCount;
            }
        }
    }
    
    public void StartMatchmaking()
    {
        lock (_sync)
        {
            _matchmakingEnabled = true; 
        }
    }

    public void StopMatchmaking()
    {
        lock (_sync)
        {
            _matchmakingEnabled = false;
        }
    }

    public void StartFillQueue()
    {
        lock (_sync)
        {
            _fillQueueEnabled = true; 
        }
    }

    public void StopFillQueue()
    {
        lock (_sync)
        {
            _fillQueueEnabled = false;
        }
    }

    public void SetTargetMatchmakingWorkersCount(int count)
    {
        lock (_sync)
        {
            // TODO убрать хардкод
            _targetMatchmakingWorkersCount = Math.Clamp(count, 0, MaxMatchmakingWorkersCount);
        }
    }
}