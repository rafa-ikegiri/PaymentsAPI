using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PaymentsAPI.Application.Interfaces;
using PaymentsAPI.Contracts.Events;
using PaymentsAPI.Contracts.Requests;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace PaymentsAPI.Infrastructure.Messaging;

public class PaymentConsumer
{
    private readonly ILogger<PaymentConsumer> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly PaymentProcessedPublisher _publisher;

    public PaymentConsumer(
    ILogger<PaymentConsumer> logger,
    IServiceScopeFactory scopeFactory,
    PaymentProcessedPublisher publisher)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _publisher = publisher;
    }

    public void Start()
    {
        _logger.LogInformation(
            "Consumer RabbitMQ iniciado.");

        var factory = new ConnectionFactory
        {
            HostName =
        Environment.GetEnvironmentVariable(
            "RABBITMQ_HOST")
        ?? "localhost"
        };

        IConnection? connection = null;

        while (connection is null)
        {
            try
            {
                connection = factory.CreateConnection();

                _logger.LogInformation(
                    "Conectado ao RabbitMQ.");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "RabbitMQ indisponível. Nova tentativa em 5 segundos.");

                Thread.Sleep(5000);
            }
        }

        var channel =
            connection.CreateModel();

        channel.QueueDeclare(
            queue: "payments",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var consumer =
            new EventingBasicConsumer(channel);

        consumer.Received += async (sender, e) =>
        {
            try
            {
                var body = e.Body.ToArray();

                var message =
                    Encoding.UTF8.GetString(body);

                _logger.LogInformation(
                    "Mensagem recebida do RabbitMQ: {Message}",
                    message);

                var order =
                    JsonSerializer.Deserialize<OrderPlacedEvent>(
                        message);

                if (order is null)
                {
                    _logger.LogWarning(
                        "Mensagem inválida.");

                    return;
                }

                using var scope =
                    _scopeFactory.CreateScope();

                var paymentService =
                    scope.ServiceProvider
                        .GetRequiredService<IPaymentService>();

                var request =
                    new ProcessPaymentRequest(
                        order.UserId,
                        order.GameId,
                        order.Amount);

                var payment =
                    await paymentService.ProcessAsync(request);

                var paymentProcessedEvent =
                new PaymentProcessedEvent(
                    payment.Id,
                    payment.UserId,
                    payment.GameId,
                    payment.Amount,
                    payment.Status);

                _publisher.Publish(
                    paymentProcessedEvent);

                _logger.LogInformation(
                    "Evento PaymentProcessedEvent publicado. Id: {PaymentId}",
                    payment.Id);

                _logger.LogInformation(
                    "Pagamento processado. Id: {Id} | Status: {Status}",
                    payment.Id,
                    payment.Status);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erro ao processar mensagem do RabbitMQ.");
            }
        };

        channel.BasicConsume(
            queue: "payments",
            autoAck: true,
            consumer: consumer);
    }
}