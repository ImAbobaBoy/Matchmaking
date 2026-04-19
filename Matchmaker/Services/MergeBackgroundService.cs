using Matchmaker.Models.Interfaces;

namespace Matchmaker.Services;

public class MergeBackgroundService :  BackgroundService
{
    private readonly int _workerId;
    private readonly IIncomingQueueStore _incomingQueueStore;
    private readonly IActivePoolStore _activePoolStore;
    private readonly ILogger<MergeBackgroundService> _logger;
    private const int WorkerDelay = 200;
    
    public MergeBackgroundService(
        int workerId,
        IIncomingQueueStore incomingQueueStore,
        IActivePoolStore activePoolStore,
        ILogger<MergeBackgroundService> logger)
    {
        _workerId = workerId;
        _incomingQueueStore = incomingQueueStore;
        _activePoolStore = activePoolStore;
        _logger = logger;
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Merge Worker {WorkerId} started", _workerId);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var newPlayers = _incomingQueueStore.DrainAll();
                _activePoolStore.MergeIncoming(newPlayers);
                _activePoolStore.CleanupMatched();
                
                await Task.Delay(TimeSpan.FromMilliseconds(WorkerDelay), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Merge Worker {WorkerId} failed", _workerId);
                await Task.Delay(TimeSpan.FromMilliseconds(WorkerDelay), stoppingToken);
            }
        }

        _logger.LogInformation("Merge Worker {WorkerId} stopped", _workerId);
    }
}