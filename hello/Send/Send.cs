using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

var factory = new ConnectionFactory { HostName = "localhost" };
using var connection = await  factory.CreateConnectionAsync();
using var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync(queue: "hello",
                                durable: false,
                                exclusive: false,
                                autoDelete: false,
                                arguments: null);

string? message = "";
Console.WriteLine(" Enter your Message and prees [ENTER]: ");

while (true)
{
    message = Console.ReadLine();
    if (message == "")
    {
        break;
    }
    var person = new Person() { Id = int.Parse(message.Split(' ')[0]),  
                                Name = message.Split(' ')[1],
                                Idade = int.Parse(message.Split(' ')[2]),
    };
    message = JsonSerializer.Serialize(person);

    var body = Encoding.UTF8.GetBytes(message);

    await channel.BasicPublishAsync(exchange: string.Empty,
                                    routingKey: "hello",
                                    body: body);

    Console.WriteLine($" [x] Sent {message}");

}

class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Idade { get; set; }
}