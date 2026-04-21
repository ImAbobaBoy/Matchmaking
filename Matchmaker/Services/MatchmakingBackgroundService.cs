using Matchmaker.Helpers.Interfaces;
using Matchmaker.Models;
using Matchmaker.Models.Interfaces;
using Microsoft.Extensions.Hosting;

namespace Matchmaker.Services;

public sealed class MatchmakingBackgroundService : BackgroundService
{
    private readonly int _workerId;
    private readonly IActivePoolStore _activePoolStore;
    private readonly IMatchStore _matchStore;
    private readonly ILogger<MatchmakingBackgroundService> _logger;
    private readonly IWorkerStateStore _workerStateStore;
    private readonly ITimeHelper _timeHelper;
    private const int WorkerDelay = 10;
    private const int CheckEnabledDelay = 1000;

    public MatchmakingBackgroundService(
        int workerId,
        IActivePoolStore activePoolStore,
        IMatchStore matchStore,
        IWorkerStateStore workerStateStore,
        ITimeHelper timeHelper,
        ILogger<MatchmakingBackgroundService> logger)
    {
        _workerId = workerId;
        _activePoolStore = activePoolStore;
        _matchStore = matchStore;
        _workerStateStore = workerStateStore;
        _timeHelper = timeHelper;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Matchmaking Worker {WorkerId} started", _workerId);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (_workerId > _workerStateStore.TargetMatchmakingWorkersCount 
                    || !_workerStateStore.MatchmakingEnabled)
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(CheckEnabledDelay), stoppingToken);
                    continue;
                }

                const int countInMatch = 10;
                var snapshot = _activePoolStore.GetSnapshot();
                
                if (TryTakePlayers(snapshot, countInMatch, out var players))
                {
                    var finalizedPlayers = new List<QueueEntry>(players.Count);

                    foreach (var player in players)
                    {
                        var marked = player.TryMarkMatched();
                        finalizedPlayers.Add(player);

                        if (!marked)
                        {
                            throw new InvalidOperationException("Reserved player could not be marked as matched.");
                        }
                    }

                    if (finalizedPlayers.Count == countInMatch)
                    {
                        var match = new Match
                        {
                            Id = Guid.NewGuid(),
                            Players = finalizedPlayers.ToList(),
                            CreatedAtUtc = DateTime.UtcNow
                        };

                        _matchStore.Add(match);
                    }
                    else
                    {
                        foreach (var player in finalizedPlayers)
                        {
                            player.TryRelease();
                        }
                    }
                }

                if (snapshot.Length < 10)
                {
                    _timeHelper.StopSw();
                }

                await Task.Delay(TimeSpan.FromMilliseconds(WorkerDelay), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _timeHelper.StopSw();
                break;
            }
            catch (Exception ex)
            {
                _timeHelper.StopSw();
                _logger.LogError(ex, "Matchmaking Worker {WorkerId} failed", _workerId);
                await Task.Delay(TimeSpan.FromMilliseconds(WorkerDelay), stoppingToken);
            }
        }

        _logger.LogInformation("Matchmaking Worker {WorkerId} stopped", _workerId);
    }
    
    private bool TryTakePlayers(QueueEntry[] snapshot, int count, out IReadOnlyList<QueueEntry> players)
    {
        players = [];

        if (snapshot.Length < count)
        {
            return false;
        }

        QueueEntry? firstPlayer = null;

        for (var i = 0; i < snapshot.Length; i++)
        {
            var candidate = snapshot[i];

            if (!candidate.IsWaiting())
            {
                continue;
            }

            if (!candidate.TryReserve())
            {
                continue;
            }

            firstPlayer = candidate;
            break;
        }

        if (firstPlayer is null)
        {
            return false;
        }

        var resultList = new List<QueueEntry>(count)
        {
            firstPlayer
        };

        var firstPlayerRating = firstPlayer.Rating;
        
        var now = DateTime.UtcNow;
        var waitTime = now -  firstPlayer.EnqueuedAtUtc;
        var allowedDeviation = GetAllowedDeviation(waitTime);
        
        var minRating = firstPlayerRating - allowedDeviation;
        var maxRating = firstPlayerRating + allowedDeviation;

        for (var i = 0; i < snapshot.Length; i++)
        {
            var candidate = snapshot[i];

            if (ReferenceEquals(candidate, firstPlayer))
            {
                continue;
            }

            if (!candidate.IsWaiting())
            {
                continue;
            }

            if (candidate.Rating < minRating || candidate.Rating > maxRating)
            {
                continue;
            }

            if (!candidate.TryReserve())
            {
                continue;
            }

            resultList.Add(candidate);

            if (resultList.Count >= count)
            {
                players = resultList;
                return true;
            }
        }

        for (var i = 0; i < resultList.Count; i++)
        {
            resultList[i].TryRelease();
        }

        return false;
    }

    private static int GetAllowedDeviation(TimeSpan waitTime)
    {
        const int baseDeviation = 50;
        var extraDeviation = (int)(waitTime.TotalSeconds * 20);
        return Math.Min(baseDeviation + extraDeviation, 800);
    }
}