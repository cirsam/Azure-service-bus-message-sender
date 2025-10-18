using Azure.Core;
using Azure.Messaging.ServiceBus;

public class Program
{
    // Replace with your Service Bus namespace or connection string
    static string ConnectionString = "<YOURCONNECTIONSTING> like  Endpoint=sb://YourNameSapce.servicebus.windows.net/";
   static string QueueName = "<YOUR QUEUE NAME> LIKE mytestqueue";
    static async Task Main(string[] args)
    {
        await SendMessageAsync();
    }

    static async Task SendMessageAsync()
    {
        //create the service bus options

        //using Azure.Messaging.ServiceBus;

        // Replace with your Service Bus namespace or connection string
     

        // Customize retry options for the client
        /* var clientOptions = new ServiceBusClientOptions
         {
             TransportType = ServiceBusTransportType.AmqpWebSockets, // Use WebSockets for AMQP
             RetryOptions = new ServiceBusRetryOptions
             {
                 Mode = ServiceBusRetryMode.Exponential,
                 MaxRetries = 5,
                 MaxDelay = TimeSpan.FromMinutes(2)
             }*/
        //};

        var RetryOptions = new ServiceBusRetryOptions()
        {
            Mode = ServiceBusRetryMode.Exponential,
            MaxRetries = 5,
            MaxDelay = TimeSpan.FromMinutes(2),
        };

        var clientOptions = new ServiceBusClientOptions()
        {
            TransportType = ServiceBusTransportType.AmqpWebSockets,
            RetryOptions = RetryOptions,
        
        };
    






        // Create the ServiceBusClient with the custom options
        ServiceBusClient client = new ServiceBusClient(ConnectionString, clientOptions);

        // Or if using a connection string
         //ServiceBusClient client = new ServiceBusClient(connectionString, clientOptions);

        // Example of using the client to create a sender
        ServiceBusSender sender = client.CreateSender(QueueName);


        // create a sender for the queue 
        //ServiceBusSender sender = client.CreateSender(QueueName);
        Console.WriteLine("enther your name");
        string name=Console.ReadLine();
        Console.WriteLine("enther your jobTitle");
        string jobTitle=Console.ReadLine();

        ServiceBusMessage message = new ServiceBusMessage($"This is a Message from the App pmessageSender to Aure service bus the user entered their name {name} and job title {jobTitle} into the console App");

        // create a message that we can send
        //ServiceBusMessage message = new ServiceBusMessage("This is a Message from the App pmessage Sender to Aure service bus");

        // send the message
        await sender.SendMessageAsync(message);

        Console.WriteLine($"Sent a single message to the queue: {QueueName}");
    }
}