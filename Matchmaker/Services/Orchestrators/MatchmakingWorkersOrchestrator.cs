using Matchmaker.Models;
using Matchmaker.Models.Interfaces;

namespace Matchmaker.Services;

public class MatchmakingWorkersOrchestrator : BackgroundService
{
    private readonly IActivePoolStore _activePoolStore;
    private readonly ILogger<MatchmakingWorkersOrchestrator> _logger;
    private readonly IWorkerStateStore _workerStateStore;

    private const int WorkerDelay = 1000;

    public MatchmakingWorkersOrchestrator(
        IActivePoolStore activePoolStore,
        IWorkerStateStore workerStateStore,
        ILogger<MatchmakingWorkersOrchestrator> logger)
    {
        _activePoolStore = activePoolStore;
        _workerStateStore = workerStateStore;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Matchmaking Workers Orchestrator started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var snapshot = _activePoolStore.GetSnapshot();
                var waitingPlayersCount = snapshot.Count(x => x.Status == QueueEntryStatus.Waiting);

                var targetWorkers = GetTargetWorkers(waitingPlayersCount);
                _workerStateStore.SetTargetMatchmakingWorkersCount(targetWorkers);

                await Task.Delay(TimeSpan.FromMilliseconds(WorkerDelay), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Matchmaking Workers Orchestrator failed");
                await Task.Delay(TimeSpan.FromMilliseconds(WorkerDelay), stoppingToken);
            }
        }

        _logger.LogInformation("Matchmaking Workers Orchestrator stopped");
    }

    private static int GetTargetWorkers(int waitingPlayersCount)
    {
        if (waitingPlayersCount < 500)
        {
            return 1;
        }

        if (waitingPlayersCount < 1000)
        {
            return 2;
        }

        if (waitingPlayersCount < 2000)
        {
            return 3;
        }

        if (waitingPlayersCount < 3000)
        {
            return 5;
        }

        if (waitingPlayersCount < 4000)
        {
            return 7;
        }

        return 10;
    }
}