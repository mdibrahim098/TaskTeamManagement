using System.Text;
using System.Text.Json;
using TaskTeamManagement.Application.Messaging;
using RabbitMQ.Client;

namespace TaskTeamManagement.Infrastructure.Messaging
{
    public class RabbitMqPublisher : IEventPublisher
    {
        private readonly ConnectionFactory _factory;

        public RabbitMqPublisher(string hostName, string userName = "guest", string password = "guest")
        {
            _factory = new ConnectionFactory
            {
                HostName = hostName,
                UserName = userName,
                Password = password
            };
        }

        public Task PublishAsync(string queue, object payload)
        {
            // Synchronous API, wrapped in Task for async signature
            using (var connection = _factory.CreateConnection())
            using (var channel = connection.CreateModel())
            {
                channel.QueueDeclare(
                    queue: queue,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null);

                var json = JsonSerializer.Serialize(payload);
                var body = Encoding.UTF8.GetBytes(json);

                var props = channel.CreateBasicProperties();
                props.Persistent = true;

                channel.BasicPublish(
                    exchange: "",
                    routingKey: queue,
                    mandatory: false,
                    basicProperties: props,
                    body: body);
            }

            return Task.CompletedTask;
        }
    }
}
