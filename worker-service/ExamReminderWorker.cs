namespace WorkerService;

public class ExamReminderWorker : BackgroundService
{
    private readonly ILogger<ExamReminderWorker> _logger;

    public ExamReminderWorker(ILogger<ExamReminderWorker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Sınav hatırlatma worker çalıştı.");
            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }
}