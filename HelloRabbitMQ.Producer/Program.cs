using RabbitMQ.Client;
using System.Text;

Console.WriteLine("=== RabbitMQ Producer ===");
Console.WriteLine("Starting producer...\\n");

// Konfigurasi RabbitMQ
var factory = new ConnectionFactory
{
    HostName = "localhost",
    Port = 5672,
    UserName = "admin",
    Password = "admin123"
};

try
{
    // Buat connection dan channel
    using var connection = factory.CreateConnection();
    using var channel = connection.CreateModel();

    // Deklarasi queue
    string queueName = "hello_queue";
    channel.QueueDeclare(
        queue: queueName,
        durable: false,      // Queue tidak persistent
        exclusive: false,    // Queue bisa diakses connection lain
        autoDelete: false,   // Queue tidak dihapus otomatis
        arguments: null
    );

    Console.WriteLine($"Queue '{queueName}' berhasil dideklarasi");
    Console.WriteLine("Ketik pesan yang ingin dikirim (ketik 'exit' untuk keluar):\\n");

    while (true)
    {
        Console.Write("Pesan: ");
        string? message = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(message))
        {
            Console.WriteLine("❌ Pesan tidak boleh kosong!\\n");
            continue;
        }

        if (message.Equals("exit", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("\\n👋 Keluar dari producer...");
            break;
        }

        // Convert message ke bytes
        byte[] body = Encoding.UTF8.GetBytes(message);

        // Kirim pesan ke queue
        channel.BasicPublish(
            exchange: "",           // Default exchange
            routingKey: queueName,  // Routing ke queue yang dituju
            basicProperties: null,
            body: body
        );

        Console.WriteLine($"✅ Pesan terkirim: '{message}'\\n");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"\\n❌ Error: {ex.Message}");
    Console.WriteLine("\\n💡 Pastikan RabbitMQ sudah running!");
    Console.WriteLine("   Jalankan: docker-compose up -d");
}

Console.WriteLine("\\nTekan tombol apapun untuk keluar...");
Console.ReadKey();