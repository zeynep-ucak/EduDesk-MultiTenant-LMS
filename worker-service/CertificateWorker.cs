namespace WorkerService;

public class CertificateWorker : BackgroundService
{
    private readonly ILogger<CertificateWorker> _logger;

    public CertificateWorker(ILogger<CertificateWorker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Sertifika üretim worker çalıştı.");
            await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
        }
    }
}