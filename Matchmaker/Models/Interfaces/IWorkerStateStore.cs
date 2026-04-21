namespace Matchmaker.Models.Interfaces;

public interface IWorkerStateStore
{
    bool MatchmakingEnabled { get; }
    bool FillQueueEnabled { get; }
    int TargetMatchmakingWorkersCount { get; }

    void StartMatchmaking();
    void StopMatchmaking();
    
    void StartFillQueue();
    void StopFillQueue();
    
    void SetTargetMatchmakingWorkersCount(int count);
}