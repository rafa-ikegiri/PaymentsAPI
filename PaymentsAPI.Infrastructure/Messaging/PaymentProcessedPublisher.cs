using PaymentsAPI.Contracts.Events;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace PaymentsAPI.Infrastructure.Messaging;

public class PaymentProcessedPublisher
{
    public void Publish(
        PaymentProcessedEvent message)
    {
        var factory = new ConnectionFactory
        {
            HostName =
        Environment.GetEnvironmentVariable(
            "RABBITMQ_HOST")
        ?? "localhost"
        };

        using var connection =
            factory.CreateConnection();

        using var channel =
            connection.CreateModel();

        channel.ExchangeDeclare(
            exchange: "payment-processed-exchange",
            type: ExchangeType.Fanout,
            durable: true);

        var body = Encoding.UTF8.GetBytes(
            JsonSerializer.Serialize(message));

        channel.BasicPublish(
            exchange: "payment-processed-exchange",
            routingKey: "",
            basicProperties: null,
            body: body);
    }
}