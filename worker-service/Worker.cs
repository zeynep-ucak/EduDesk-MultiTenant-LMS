using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace WorkerService;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        IConnection? connection = null;

        while (connection == null && !stoppingToken.IsCancellationRequested)
        {
            try
            {
                var factory = new ConnectionFactory()
                {
                    HostName = "rabbitmq"
                };

                connection = factory.CreateConnection();

                _logger.LogInformation("RabbitMQ bağlantısı başarılı.");
            }
            catch
            {
                _logger.LogWarning("RabbitMQ henüz hazır değil, 5 saniye sonra tekrar deneniyor...");
                await Task.Delay(5000, stoppingToken);
            }
        }

        if (connection == null)
            return;

        var channel = connection.CreateModel();

        channel.QueueDeclare(
            queue: "ticket_queue",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        var consumer = new EventingBasicConsumer(channel);

        consumer.Received += (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            _logger.LogInformation("RabbitMQ mesajı alındı: {message}", message);
        };

        channel.BasicConsume(
            queue: "ticket_queue",
            autoAck: true,
            consumer: consumer
        );

        _logger.LogInformation("RabbitMQ Consumer başlatıldı.");

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
        }

        channel.Close();
        connection.Close();
    }
}