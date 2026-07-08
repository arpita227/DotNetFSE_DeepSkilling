// ============================================================
// ChatProducer  –  Program.cs  (Exercise 6)
// ============================================================
//
// WHAT THIS DOES:
//   This is the Kafka PUBLISHER (Producer).
//   It reads chat messages from the keyboard and sends them
//   to the Kafka topic "chat-messages".
//
// HOW KAFKA WORKS (Architecture):
// ┌────────────────────────────────────────────────────────┐
// │  Zookeeper  (port 2181) – manages cluster metadata     │
// │  Broker     (port 9092) – stores & routes messages     │
// │  Topic      "chat-messages" – logical message channel  │
// │  Partition  – ordered, immutable log within a Topic    │
// │  Producer   – writes records to a Topic               │
// │  Consumer   – reads records from a Topic              │
// └────────────────────────────────────────────────────────┘
//
// PRE-REQUISITES (run in separate terminals):
//   1. Start Zookeeper:
//      .\bin\windows\zookeeper-server-start.bat .\config\zookeeper.properties
//
//   2. Start Kafka Broker:
//      .\bin\windows\kafka-server-start.bat .\config\server.properties
//
//   3. Create Topic (one-time):
//      .\bin\windows\kafka-topics.bat --create --topic chat-messages
//          --bootstrap-server localhost:9092 --partitions 1 --replication-factor 1
//
// USAGE:
//   dotnet run
//   → Enter your name, then type messages.
//   → Type 'exit' to quit.
// ============================================================

using Confluent.Kafka;

const string KAFKA_BOOTSTRAP = "localhost:9092";
const string TOPIC           = "chat-messages";

// ── Console styling ──────────────────────────────────────────
Console.Title = "Kafka Chat – Publisher";
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("╔══════════════════════════════════════════════╗");
Console.WriteLine("║         Kafka Chat  –  PRODUCER / PUBLISHER  ║");
Console.WriteLine("╚══════════════════════════════════════════════╝");
Console.ResetColor();
Console.WriteLine();
Console.WriteLine($"  Bootstrap Server : {KAFKA_BOOTSTRAP}");
Console.WriteLine($"  Topic            : {TOPIC}");
Console.WriteLine();

// ── Ask for username ─────────────────────────────────────────
Console.ForegroundColor = ConsoleColor.Yellow;
Console.Write("  Enter your name  : ");
Console.ResetColor();
string senderName = Console.ReadLine()?.Trim() ?? "Anonymous";
if (string.IsNullOrEmpty(senderName)) senderName = "Anonymous";

Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine($"  Hello, {senderName}! Start typing to send messages.");
Console.WriteLine("  Type 'exit' to quit.");
Console.ResetColor();
Console.WriteLine(new string('─', 50));
Console.WriteLine();

// ── Kafka Producer configuration ─────────────────────────────
// BootstrapServers: comma-separated list of Kafka broker addresses.
//   The producer uses this to bootstrap and discover the full cluster.
//
// Key   = Null   (we don't need message routing by key here)
// Value = string (the chat message text)
var producerConfig = new ProducerConfig
{
    BootstrapServers = KAFKA_BOOTSTRAP,

    // Acknowledgment mode:
    //   Acks.None  = fire and forget (fastest, may lose messages)
    //   Acks.All   = wait for all replicas (safest)
    //   Acks.Leader= wait for leader only (balanced) ← default
    Acks = Acks.Leader,

    // Retry on transient failures
    MessageSendMaxRetries = 3
};

// ── Build and use the Producer ───────────────────────────────
using var producer = new ProducerBuilder<Null, string>(producerConfig).Build();

Console.WriteLine("  Producer ready. Connecting to Kafka broker...");
Console.WriteLine();

while (true)
{
    // Show the prompt
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write($"  [{senderName}] ");
    Console.ResetColor();

    string? input = Console.ReadLine();
    if (input == null) continue;
    input = input.Trim();

    // Exit command
    if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n  Disconnecting from Kafka...");
        Console.ResetColor();
        break;
    }

    if (string.IsNullOrEmpty(input)) continue;

    // ── Compose the message ───────────────────────────────────
    // Format: "[HH:mm:ss] SenderName: message"
    string timestamp = DateTime.Now.ToString("HH:mm:ss");
    string chatMessage = $"[{timestamp}] {senderName}: {input}";

    try
    {
        // ── Produce the message to Kafka ──────────────────────
        // ProduceAsync() sends the message to the broker and waits
        // for acknowledgment (based on Acks config above).
        //
        // Message<TKey, TValue>:
        //   Key   = Null  (no partition routing key)
        //   Value = string (the chat text, UTF-8 encoded by Confluent.Kafka)
        var deliveryResult = await producer.ProduceAsync(
            TOPIC,
            new Message<Null, string> { Value = chatMessage });

        // Show delivery confirmation
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine($"  ✓ Delivered → Partition [{deliveryResult.Partition.Value}] " +
                          $"Offset [{deliveryResult.Offset.Value}]");
        Console.ResetColor();
    }
    catch (ProduceException<Null, string> ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  ✗ Delivery failed: {ex.Error.Reason}");
        Console.ResetColor();
    }
}

// Flush ensures all buffered messages are sent before the app exits
producer.Flush(TimeSpan.FromSeconds(5));

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("  Goodbye!");
Console.ResetColor();
