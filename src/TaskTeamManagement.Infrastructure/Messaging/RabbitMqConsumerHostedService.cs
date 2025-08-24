using System;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace TaskTeamManagement.Infrastructure.Messaging
{
    public class RabbitMqConsumerHostedService : BackgroundService
    {
        private readonly ILogger<RabbitMqConsumerHostedService> _logger;
        private readonly ConnectionFactory _factory;
        private IConnection? _connection;
        private IModel? _channel;

        public RabbitMqConsumerHostedService(ILogger<RabbitMqConsumerHostedService> logger)
        {
            _logger = logger;
            _factory = new ConnectionFactory
            {
                HostName = "rabbitmq",
                UserName = "guest",
                Password = "guest"
            };
        }

        public override Task StartAsync(CancellationToken cancellationToken)
        {
            // Create connection and channel
            _connection = _factory.CreateConnection();
            _channel = _connection.CreateModel();

            // Declare queue
            _channel.QueueDeclare(
                queue: "task.events",
                durable: true,
                exclusive: false,
                autoDelete: false
            );

            // Set up consumer
            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += (ch, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                _logger.LogInformation("Consumed message from task.events: {Message}", message);

                _channel?.BasicAck(ea.DeliveryTag, false);
            };

            _channel.BasicConsume(queue: "task.events", autoAck: false, consumer: consumer);

            return base.StartAsync(cancellationToken);
        }

        public override Task StopAsync(CancellationToken cancellationToken)
        {
            _channel?.Close();
            _connection?.Close();
            return base.StopAsync(cancellationToken);
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken) => Task.CompletedTask;
    }
}
