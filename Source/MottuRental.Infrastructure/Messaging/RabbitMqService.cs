using Microsoft.Extensions.Configuration;
using MottuRental.Application.Interfaces;
using MottuRental.Domain.Entities;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MottuRental.Infrastructure.Messaging
{
    public class RabbitMqService : IMessagingService, IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;

        public RabbitMqService(IConfiguration configuration)
        {
            var factory = new ConnectionFactory { HostName = configuration["RabbitMq:Host"] ?? "localhost" };
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
            _channel.QueueDeclare(queue: "motorcycle_created", durable: true, exclusive: false, autoDelete: false);
        }

        public Task PublishMotorcycleCreated(Motorcycle motorcycle)
        {
            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(motorcycle));
            _channel.BasicPublish(exchange: "", routingKey: "motorcycle_created", basicProperties: null, body: body);

            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _channel?.Close();
            _connection?.Close();
        }
    }
}