using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

Console.WriteLine("=== RabbitMQ Consumer ===");
Console.WriteLine("Starting consumer...\\n");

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

    // Deklarasi queue (sama dengan producer)
    string queueName = "hello_queue";
    channel.QueueDeclare(
        queue: queueName,
        durable: false,
        exclusive: false,
        autoDelete: false,
        arguments: null
    );

    Console.WriteLine($"Queue '{queueName}' berhasil dideklarasi");
    Console.WriteLine("Menunggu pesan... (tekan Ctrl+C untuk keluar)\\n");

    // Buat event consumer
    var consumer = new EventingBasicConsumer(channel);
    
    // Event handler untuk pesan yang diterima
    consumer.Received += (model, ea) =>
    {
        byte[] body = ea.Body.ToArray();
        string message = Encoding.UTF8.GetString(body);
        
        Console.WriteLine($"📨 [{DateTime.Now:HH:mm:ss}] Pesan diterima: '{message}'");
    };

    // Mulai consume pesan dengan auto-acknowledgment
    channel.BasicConsume(
        queue: queueName,
        autoAck: true,  // Auto ACK - pesan langsung dihapus dari queue
        consumer: consumer
    );

    Console.WriteLine("✅ Consumer aktif dan siap menerima pesan!\\n");
    
    // Keep console app running
    Console.WriteLine("Tekan [Enter] untuk menghentikan consumer...");
    Console.ReadLine();
}
catch (Exception ex)
{
    Console.WriteLine($"\\n❌ Error: {ex.Message}");
    Console.WriteLine("\\n💡 Pastikan RabbitMQ sudah running!");
    Console.WriteLine("   Jalankan: docker-compose up -d");
}

Console.WriteLine("\\n👋 Consumer dihentikan.");