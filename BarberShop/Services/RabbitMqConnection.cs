using RabbitMQ.Client;

namespace BarberShop.Services;

public class RabbitMqConnection : IDisposable
{
    private readonly IConnection _connection;

    public RabbitMqConnection()
    {
        //var factory = new ConnectionFactory
        //{ 
        //    HostName = "localhost",
        //    UserName = "guest",
        //    Password = "guest",
        //    DispatchConsumersAsync = true
        //};
        var factory = new ConnectionFactory { HostName = "localhost", UserName = "admin", Password = "SuperSecret123!", DispatchConsumersAsync = true };


        _connection = factory.CreateConnection();
    }

    public IModel CreateChannel() => _connection.CreateModel();

    public void Dispose()
    {
        _connection.Dispose();
    }
}
