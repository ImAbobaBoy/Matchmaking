using Matchmaker.Helpers;
using Matchmaker.Helpers.Interfaces;
using Matchmaker.Models;
using Matchmaker.Models.Interfaces;
using Matchmaker.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

builder.Services.AddSingleton<IQueueStore, InMemoryQueueStore>();
builder.Services.AddSingleton<IMatchStore, InMemoryMatchStore>();
builder.Services.AddSingleton<IActivePoolStore, ActivePoolStore>();
builder.Services.AddSingleton<IIncomingQueueStore, IncomingQueueStore>();
builder.Services.AddSingleton<IWorkerStateStore, WorkerStateStore>();
builder.Services.AddSingleton<ITimeHelper, TimeHelper>();

const int countMmWorkers = 25;
for (var workerId = 1; workerId <= countMmWorkers; workerId++)
{
    var currentWorkerId = workerId;
    
    builder.Services.AddSingleton<IHostedService>(sp =>
        new MatchmakingBackgroundService(
            workerId: currentWorkerId,
            activePoolStore: sp.GetRequiredService<IActivePoolStore>(),
            matchStore: sp.GetRequiredService<IMatchStore>(),
            workerStateStore: sp.GetRequiredService<IWorkerStateStore>(),
            timeHelper: sp.GetRequiredService<ITimeHelper>(),
            logger: sp.GetRequiredService<ILogger<MatchmakingBackgroundService>>()));
}

const int countFqWorkers = 5;
for (var workerId = 1; workerId <= countFqWorkers; workerId++)
{
    var currentWorkerId = workerId;
    
    builder.Services.AddSingleton<IHostedService>(sp =>
        new FillQueueBackgroundService(
            workerId: currentWorkerId,
            incomingQueueStore: sp.GetRequiredService<IIncomingQueueStore>(),
            workerStateStore: sp.GetRequiredService<IWorkerStateStore>(),
            logger: sp.GetRequiredService<ILogger<FillQueueBackgroundService>>()));
}

const int countMergeWorkers = 1;
for (var workerId = 1; workerId <= countMergeWorkers; workerId++)
{
    var currentWorkerId = workerId;
    
    builder.Services.AddSingleton<IHostedService>(sp =>
        new MergeBackgroundService(
            workerId: currentWorkerId,
            incomingQueueStore: sp.GetRequiredService<IIncomingQueueStore>(),
            activePoolStore: sp.GetRequiredService<IActivePoolStore>(),
            logger: sp.GetRequiredService<ILogger<MergeBackgroundService>>()));
}

const int countMmOrchestrators = 1;
for (var workerId = 1; workerId <= countMmOrchestrators; workerId++)
{
    builder.Services.AddSingleton<IHostedService>(sp =>
        new MatchmakingWorkersOrchestrator(
            workerStateStore: sp.GetRequiredService<IWorkerStateStore>(),
            activePoolStore: sp.GetRequiredService<IActivePoolStore>(),
            logger: sp.GetRequiredService<ILogger<MatchmakingWorkersOrchestrator>>()));
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.UseHttpsRedirection();

app.Run();