using Microsoft.Extensions.Configuration;
using MottuRental.Application.Interfaces;
using MottuRental.Domain.Entities;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace MottuRental.Infrastructure.Messaging
{
    public class RabbitMqService(IConfiguration configuration) : IMessagingService
    {
        public async Task PublishMotorcycleCreated(Motorcycle motorcycle)
        {
            var factory = new ConnectionFactory { HostName = configuration["RabbitMq:Host"] ?? "localhost" };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(queue: "motorcycle_created",
                                 durable: true,
                                 exclusive: false,
                                 autoDelete: false,
                                 arguments: null);

            var json = JsonSerializer.Serialize(motorcycle);
            var body = Encoding.UTF8.GetBytes(json);

            channel.BasicPublish(exchange: string.Empty,
                                 routingKey: "motorcycle_created",
                                 basicProperties: null,
                                 body: body);

            await Task.CompletedTask;
        }
    }
}
