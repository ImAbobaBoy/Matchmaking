using Matchmaker.Helpers.Interfaces;
using Matchmaker.Models;
using Matchmaker.Models.Interfaces;
using Matchmaker.Services;
using Microsoft.AspNetCore.Mvc;

namespace Matchmaker.Controllers;

[ApiController]
[Route("matchmaking")]
public sealed class MatchmakingController : ControllerBase
{
    private readonly IIncomingQueueStore _incomingQueueStore;
    private readonly IActivePoolStore _activePoolStore;
    private readonly IMatchStore _matchStore;
    private readonly ITimeHelper _timeHelper;

    public MatchmakingController(
        IIncomingQueueStore incomingQueueStore, 
        IActivePoolStore activePoolStore,
        IMatchStore matchStore, 
        ITimeHelper timeHelper)
    {
        _incomingQueueStore = incomingQueueStore;
        _activePoolStore = activePoolStore;
        _matchStore = matchStore;
        _timeHelper = timeHelper;
    }

    [HttpPost("fill-queue")]
    public IActionResult FillQueue(int count = 10000, int minRating = 0, int maxRating = 5000)
    {
        _incomingQueueStore.AddGaussianRandom(count, minRating, maxRating);

        return Ok(new
        {
            Added = count,
            Total = _incomingQueueStore.Count
        });
    }
    
    [HttpGet("queue-incoming-count")]
    public IActionResult GetIncomingQueueCount()
    {
        var playersCount = _incomingQueueStore.Count;
        return Ok(playersCount);
    }
    
    [HttpGet("queue-active-count")]
    public IActionResult GetActiveQueueCount()
    {
        var playersCount = _activePoolStore.Count;
        return Ok(playersCount);
    }

    [HttpGet("matches")]
    public IActionResult GetMatches(int skip = 0, int take = 100)
    {
        var matches = _matchStore.GetAll();

        var result = matches
            .Reverse()
            .Skip(skip)
            .Take(take)
            .ToList();

        return Ok(result);
    }
    
    [HttpGet("matches-count")]
    public IActionResult GetMatchesCount()
    {
        var matchesCount = _matchStore.Count;
        return Ok(matchesCount);
    }

    [HttpGet("get-time")]
    public IActionResult GetGetTime()
    {
        var time = _timeHelper.TimeMilliseconds;
        return Ok(time);
    }
    
    [HttpGet("waiting-players")]
    public IActionResult GetWaitingPlayers(int skip = 0, int take = 100)
    {
        var snapshot = _activePoolStore.GetSnapshot();

        var waitingPlayers = snapshot
            .Where(x => x.Status == QueueEntryStatus.Waiting)
            .OrderBy(x => x.Rating)
            .Skip(skip)
            .Take(take)
            .Select(x => new
            {
                Id = x.Id,
                Rating = x.Rating,
                EnqueuedAtUtc = x.EnqueuedAtUtc,
                Status = x.Status
            })
            .ToList();

        return Ok(waitingPlayers);
    }
    
    [HttpGet("waiting-players-count")]
    public IActionResult GetWaitingPlayersCount(int skip = 0, int take = 100)
    {
        var snapshot = _activePoolStore.GetSnapshot();

        var waitingPlayers = snapshot
            .Where(x => x.Status == QueueEntryStatus.Waiting)
            .OrderBy(x => x.Rating)
            .Skip(skip)
            .Take(take)
            .Select(x => new
            {
                Id = x.Id,
                Rating = x.Rating,
                EnqueuedAtUtc = x.EnqueuedAtUtc,
                Status = x.Status
            })
            .ToList();

        return Ok(waitingPlayers.Count);
    }
    
    [HttpGet("long-waiting-players")]
    public IActionResult GetLongWaitingPlayers(int skip = 0, int take = 100)
    {
        if (skip < 0)
        {
            skip = 0;
        }

        if (take <= 0)
        {
            take = 100;
        }

        var snapshot = _activePoolStore.GetSnapshot();

        var result = snapshot
            .Where(x => x.IsWaiting() && x.IsLongWaiting())
            .OrderByDescending(x => x.EnqueuedAtUtc)
            .Skip(skip)
            .Take(take)
            .Select(x => new
            {
                x.Id,
                x.Rating,
                x.EnqueuedAtUtc,
                WaitingSeconds = (DateTime.UtcNow - x.EnqueuedAtUtc).TotalSeconds
            })
            .ToList();

        return Ok(result);
    }
    
    [HttpGet("long-waiting-players-count")]
    public IActionResult GetLongWaitingPlayersCount()
    {
        var snapshot = _activePoolStore.GetSnapshot();

        var count = snapshot.Count(x => x.IsWaiting() && x.IsLongWaiting());

        return Ok(count);
    }
}