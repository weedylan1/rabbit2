using System;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using BarberShop.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace BarberShop.Services;

public class BarberQueueProcessor : BackgroundService
{
    private readonly BarberShopState _state;
    private readonly RabbitMqConnection _connection;
    private readonly ILogger<BarberQueueProcessor> _logger;

    public BarberQueueProcessor(BarberShopState state, RabbitMqConnection connection, ILogger<BarberQueueProcessor> logger)
    {
        _state = state;
        _connection = connection;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var channel = _connection.CreateChannel();
        var generalConsumer = new AsyncEventingBasicConsumer(channel);
        generalConsumer.Received += HandleCustomerAsync;

        // Use the overload that accepts consumerTag / noLocal / exclusive / arguments to match the installed RabbitMQ.Client
        channel.BasicConsume(
            queue: CustomerProducer.GeneralQueue,
            autoAck: true,
            consumerTag: string.Empty,
            noLocal: false,
            exclusive: false,
            arguments: null,
            consumer: generalConsumer);

        foreach (var barber in _state.Barbers)
        {
            var queueName = $"{CustomerProducer.PersonalQueuePrefix}{barber.Name}";

            // include 'arguments' parameter (null) to match declared overload
            channel.QueueDeclare(
                queue: queueName,
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.Received += HandleCustomerAsync;

            channel.BasicConsume(
                queue: queueName,
                autoAck: true,
                consumerTag: string.Empty,
                noLocal: false,
                exclusive: false,
                arguments: null,
                consumer: consumer);
        }

        return Task.CompletedTask;
    }

    private Task HandleCustomerAsync(object sender, BasicDeliverEventArgs args)
    {
        var request = JsonSerializer.Deserialize<CustomerRequest>(Encoding.UTF8.GetString(args.Body.ToArray()));
        if (request is null)
        {
            _logger.LogWarning("Received an empty request message");
            return Task.CompletedTask;
        }

        _state.Enqueue(request);
        _logger.LogInformation("Queued customer {Customer}", request.DisplayName);
        _ = TryDispatchAsync();
        return Task.CompletedTask;
    }

    private Task TryDispatchAsync()
    {
        foreach (var barber in _state.Barbers)
        {
            if (barber.IsBusy)
            {
                continue;
            }

            var nextCustomer = _state.TryDequeueForBarber(barber.Name);
            if (nextCustomer is null)
            {
                continue;
            }

            _state.AssignCustomer(barber.Name, nextCustomer.Name);
            _ = SimulateHaircutAsync(barber.Name, nextCustomer.Name);
        }

        return Task.CompletedTask;
    }
     
    private async Task SimulateHaircutAsync(string barberName, string customerName)
    {
        _logger.LogInformation("{Barber} started with {Customer}", barberName, customerName);
        await Task.Delay(TimeSpan.FromSeconds(60));
        _state.CompleteCustomer(barberName);
        _logger.LogInformation("{Barber} finished with {Customer}", barberName, customerName);
        await TryDispatchAsync();
    }
}
