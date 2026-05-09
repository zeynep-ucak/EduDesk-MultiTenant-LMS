namespace WorkerService;

public class SlaMonitorWorker : BackgroundService
{
    private readonly ILogger<SlaMonitorWorker> _logger;

    public SlaMonitorWorker(ILogger<SlaMonitorWorker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("SLA kontrol worker çalıştı.");
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}