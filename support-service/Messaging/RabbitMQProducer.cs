using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace SupportService.Messaging;

public class RabbitMQProducer
{
    public void SendTicketMessage<T>(T message)
    {
        // Bağlantı ayarları
        var factory = new ConnectionFactory
        {
            HostName = "rabbitmq"
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        // Durable queue
        channel.QueueDeclare(
            queue: "ticket_queue",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        // Mesajı JSON'a çeviriyoruz
        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        // Persistent message
        var properties = channel.CreateBasicProperties();
        properties.Persistent = true;

        // RabbitMQ'ya gönderiyoruz
        channel.BasicPublish(
            exchange: string.Empty,
            routingKey: "ticket_queue",
            basicProperties: properties,
            body: body
        );
    }
}