using Matchmaker.Helpers.Interfaces;
using Matchmaker.Models.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Matchmaker.Controllers;

[ApiController]
[Route("workers")]
public sealed class WorkersController : ControllerBase
{
    private readonly IWorkerStateStore _workerStateStore;
    private readonly ITimeHelper _timeHelper;

    public WorkersController(
        IWorkerStateStore workerStateStore,
        ITimeHelper timeHelper)
    {
        _workerStateStore = workerStateStore;
        _timeHelper = timeHelper;
    }

    [HttpPost("matchmaking/start")]
    public IActionResult StartMatchmaking()
    {
        _workerStateStore.StartMatchmaking();
        _timeHelper.ResetSw();
        _timeHelper.StartSw();

        return Ok(new
        {
            Message = "Matchmaking started"
        });
    }

    [HttpPost("matchmaking/stop")]
    public IActionResult StopMatchmaking()
    {
        _workerStateStore.StopMatchmaking();
        _timeHelper.StopSw();

        return Ok(new
        {
            Message = "Matchmaking stopped"
        });
    }
    
    [HttpPost("matchmaking/scale")]
    public IActionResult ScaleMatchmakingWorkers(int workersCount)
    {
        _workerStateStore.SetTargetMatchmakingWorkersCount(workersCount);

        return Ok(new
        {
            TargetWorkersCount = _workerStateStore.TargetMatchmakingWorkersCount
        });
    }
    
    [HttpPost("fill-queue/start")]
    public IActionResult StartFillingQueue()
    {
        _workerStateStore.StartFillQueue();

        return Ok(new
        {
            Message = "Filling Queue started"
        });
    }

    [HttpPost("fill-queue/stop")]
    public IActionResult StopFillingQueue()
    {
        _workerStateStore.StopFillQueue();

        return Ok(new
        {
            Message = "Filling Queue stopped"
        });
    }

    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            MatchmakingEnabled = _workerStateStore.MatchmakingEnabled,
            FillQueueEnabled = _workerStateStore.FillQueueEnabled
        });
    }

    [HttpGet("matchmaking/active-matchmaking-workers-count")]
    public IActionResult GetActiveMatchmakingWorkersCount()
    {
        return Ok(_workerStateStore.TargetMatchmakingWorkersCount);
    }
}