using System.Text;
using CommandsService.Eventprocessor;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CommandsService.AsycDataServces
{
    public class MessageBusSubscriber : BackgroundService
    {
        private readonly IConfiguration _configuration;
        private readonly IEventProcessor _eventProcessor;
         private  IConnection _connection;

          private  IChannel _channel;
          private string _queueName;

        public MessageBusSubscriber(IConfiguration configuration, IEventProcessor eventProcessor)
        {
            _configuration = configuration;
            _eventProcessor = eventProcessor;

            InitializeRabbitMQ();
        }

        private void InitializeRabbitMQ()
        {
            var factory = new ConnectionFactory()
            {
                               HostName = _configuration["RabbitMQHost"] ?? "localhost",
                Port = int.Parse(_configuration["RabbitMQPort"] ?? "5672"),
            
            };

            _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();;
            _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();

            _channel.ExchangeDeclareAsync(exchange: "trigger", ExchangeType.Fanout);
            _queueName =  _channel.QueueDeclareAsync().GetAwaiter().GetResult().QueueName;
            _channel.QueueBindAsync(queue: _queueName, exchange: "trigger", routingKey:"");

            Console.WriteLine("--Listeing in the message Bus");


            _connection.ConnectionShutdownAsync += RabbitMQ_ConnectionShutDown;
              

            

        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            stoppingToken.ThrowIfCancellationRequested();
            var consumer = new AsyncEventingBasicConsumer(_channel);


            consumer.ReceivedAsync += async (ModuleHandle, ea) =>
            {
                Console.WriteLine("==> Event Recieved");
        
                var body = ea.Body;
                  var notificationMessage = Encoding.UTF8.GetString(body.ToArray());

                  _eventProcessor.ProcessEvent(notificationMessage);
            };

            _channel.BasicConsumeAsync(queue : _queueName, autoAck: true, consumer: consumer).GetAwaiter().GetResult();
            return Task.CompletedTask;
        }

   private Task RabbitMQ_ConnectionShutDown(object sender, ShutdownEventArgs e)
{
    Console.WriteLine("==> Connection Shutdown");
    return Task.CompletedTask;
}

        public override void Dispose()
        {
            if(_channel.IsOpen)
            {
                _channel.CloseAsync();
                _connection.CloseAsync();
            }
        }
    }
}