namespace WorkerService;

public class DailyReportWorker : BackgroundService
{
    private readonly ILogger<DailyReportWorker> _logger;

    public DailyReportWorker(ILogger<DailyReportWorker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Günlük tenant raporu worker çalıştı.");
            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }
    }
}