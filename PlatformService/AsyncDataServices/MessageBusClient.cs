using System.Text;
using System.Text.Json;
using PlatformService.DTOs;
using RabbitMQ.Client;

namespace PlatformService.AsyncDataServices
{
    public class MessageClient : IMessageBusClient, IDisposable
    {
        private readonly IConfiguration _configuration;
        private readonly IConnection _connection;
        private readonly IChannel _channel;

        public MessageClient(IConfiguration configuration)
        {
            _configuration = configuration;

            var factory = new ConnectionFactory()
            {
                HostName = _configuration["RabbitMQHost"] ?? "localhost",
                Port = int.Parse(_configuration["RabbitMQPort"] ?? "5672")
            };

            try
            {
                _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
                _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();

                // Declare Fanout Exchange
                _channel.ExchangeDeclareAsync("trigger", ExchangeType.Fanout, durable: true)
                        .GetAwaiter().GetResult();

                // Declare Queue + Bind it to the exchange (IMPORTANT!)
                const string queueName = "platform.created";

                _channel.QueueDeclareAsync(queue: queueName, durable: true, exclusive: false, autoDelete: false)
                        .GetAwaiter().GetResult();

                _channel.QueueBindAsync(queue: queueName, exchange: "trigger", routingKey: "")
                        .GetAwaiter().GetResult();

                _connection.ConnectionShutdownAsync += RabbitMQ_ConnectionShutdown;

                Console.WriteLine(" ====> Connected to MessageBus");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"==> Could not connect to RabbitMQ: {ex.Message}");
            }
        }

        public void PublishNewPlatform(PlatformPublishedDto platformPublishedDto)
        {
            var message = JsonSerializer.Serialize(platformPublishedDto);

            if (_connection?.IsOpen == true)
            {
                Console.WriteLine("--> RabbitMQ Connection Open, Sending message...");
                SendMessage(message);
            }
            else
            {
                Console.WriteLine("--> RabbitMQ Connection Closed, Message NOT sent");
            }
        }

        // private void SendMessage(string message)
        // {
        //     try
        //     {
        //         var body = Encoding.UTF8.GetBytes(message);

        //         _channel.BasicPublishAsync<BasicProperties>(
        //             exchange: "trigger",
        //             routingKey: "",           // Fanout ignores routing key
        //             mandatory: false,
        //             basicProperties: null,
        //             body: body
        //         );

        //         Console.WriteLine($"--> We have sent: {message}");
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine($"Error sending message: {ex.Message}");
        //     }
        // }
        private void SendMessage(string message)
{
    try
    {
        var body = Encoding.UTF8.GetBytes(message);

        var result = _channel.BasicPublishAsync<BasicProperties>(
            exchange: "trigger", 
            routingKey: "", 
            mandatory: false, 
            basicProperties: null, 
            body: body
        );

        Console.WriteLine($"--> Published to trigger exchange: {message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

        private Task RabbitMQ_ConnectionShutdown(object sender, RabbitMQ.Client.Events.ShutdownEventArgs e)
        {
            Console.WriteLine(" ====> RabbitMQ Connection Shutdown");
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            try
            {
                _channel?.CloseAsync().GetAwaiter().GetResult();
                _connection?.CloseAsync().GetAwaiter().GetResult();
            }
            catch { }
            Console.WriteLine("Message Bus Disposed");
        }
    }
}