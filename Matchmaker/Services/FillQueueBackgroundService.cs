using Matchmaker.Models;
using Matchmaker.Models.Interfaces;

namespace Matchmaker.Services;

public class FillQueueBackgroundService : BackgroundService
{
    private readonly int _workerId;
    private readonly IIncomingQueueStore _incomingQueueStore;
    private readonly ILogger<FillQueueBackgroundService> _logger;
    private readonly IWorkerStateStore _workerStateStore;
    private const int WorkerDelay = 10;
    private const int CheckEnabledDelay = 1000;
    
    public FillQueueBackgroundService(
        int workerId,
        IIncomingQueueStore incomingQueueStore,
        IWorkerStateStore workerStateStore,
        ILogger<FillQueueBackgroundService> logger)
    {
        _workerId = workerId;
        _incomingQueueStore = incomingQueueStore;
        _workerStateStore = workerStateStore;
        _logger = logger;
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("FillQueue Worker {WorkerId} started", _workerId);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (!_workerStateStore.FillQueueEnabled)
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(CheckEnabledDelay), stoppingToken);
                    continue;
                }
                
                _incomingQueueStore.AddGaussianRandom(Random.Shared.Next(1, 5), 0, 5000);

                await Task.Delay(TimeSpan.FromMilliseconds(WorkerDelay), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "FillQueue Worker {WorkerId} failed", _workerId);
                await Task.Delay(TimeSpan.FromMilliseconds(WorkerDelay), stoppingToken);
            }
        }

        _logger.LogInformation("FillQueue Worker {WorkerId} stopped", _workerId);
    }
}