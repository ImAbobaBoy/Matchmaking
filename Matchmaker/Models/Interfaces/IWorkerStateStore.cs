namespace Matchmaker.Models.Interfaces;

public interface IWorkerStateStore
{
    bool MatchmakingEnabled { get; }
    bool FillQueueEnabled { get; }

    void StartMatchmaking();
    void StopMatchmaking();
    
    void StartFillQueue();
    void StopFillQueue();
}