using Matchmaker.Models.Interfaces;

namespace Matchmaker.Models;

public sealed class WorkerStateStore : IWorkerStateStore
{
    private readonly object _sync = new();

    private bool _matchmakingEnabled;
    private bool _fillQueueEnabled;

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
}