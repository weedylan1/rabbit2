using System.Text;
using System.Text.Json;
using BarberShop.Models;
using RabbitMQ.Client;

namespace BarberShop.Services;

public class CustomerProducer
{
    public const string GeneralQueue = "barbershop.general";
    public const string PersonalQueuePrefix = "barbershop.barber.";

    private readonly RabbitMqConnection _connection;

    public CustomerProducer(RabbitMqConnection connection)
    {
        _connection = connection;

        using var channel = _connection.CreateChannel();
        channel.QueueDeclare(GeneralQueue, durable: false, exclusive: false, autoDelete: false);
    }

    public void Publish(CustomerRequest request)
    {
        var queueName = string.IsNullOrWhiteSpace(request.PreferredBarber)
            ? GeneralQueue
            : $"{PersonalQueuePrefix}{request.PreferredBarber}";

        using var channel = _connection.CreateChannel();
        channel.QueueDeclare(queueName, durable: false, exclusive: false, autoDelete: false);

        var payload = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(request));
        channel.BasicPublish(string.Empty, queueName, basicProperties: null, body: payload);
    }
}
