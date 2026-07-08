// ============================================================
// ChatConsumer  –  Program.cs  (Exercise 6)
// ============================================================
//
// WHAT THIS DOES:
//   This is the Kafka SUBSCRIBER (Consumer).
//   It continuously polls the Kafka topic "chat-messages" and
//   prints every new message to the command prompt as it arrives.
//
// HOW THE CONSUMER WORKS:
//   • Consumer Group  – consumers sharing the same GroupId form
//     a group. Kafka distributes partitions among group members
//     so each message is processed by ONE consumer in the group.
//   • AutoOffsetReset – determines where to start reading when
//     no prior offset exists for the group:
//       Latest   = only NEW messages (from now onwards)
//       Earliest = ALL messages from the beginning of the log
//   • Consume(timeout) – blocks until a message arrives or
//     the timeout elapses, then returns.
//
// PRE-REQUISITES:
//   Zookeeper and Kafka Broker must be running (see Producer).
//
// USAGE:
//   dotnet run
//   → Waits for messages. Open Producer in another terminal.
//   → Press Ctrl+C to stop.
// ============================================================

using Confluent.Kafka;

const string KAFKA_BOOTSTRAP = "localhost:9092";
const string TOPIC           = "chat-messages";
const string GROUP_ID        = "chat-consumer-group";

// ── Console styling ──────────────────────────────────────────
Console.Title = "Kafka Chat – Consumer";
Console.ForegroundColor = ConsoleColor.Magenta;
Console.WriteLine("╔══════════════════════════════════════════════╗");
Console.WriteLine("║        Kafka Chat  –  CONSUMER / LISTENER    ║");
Console.WriteLine("╚══════════════════════════════════════════════╝");
Console.ResetColor();
Console.WriteLine();
Console.WriteLine($"  Bootstrap Server : {KAFKA_BOOTSTRAP}");
Console.WriteLine($"  Topic            : {TOPIC}");
Console.WriteLine($"  Consumer Group   : {GROUP_ID}");
Console.WriteLine($"  Offset Reset     : Latest (new messages only)");
Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("  Listening for messages... Press Ctrl+C to stop.");
Console.ResetColor();
Console.WriteLine(new string('─', 50));
Console.WriteLine();

// ── Kafka Consumer configuration ─────────────────────────────
var consumerConfig = new ConsumerConfig
{
    BootstrapServers = KAFKA_BOOTSTRAP,

    // GroupId: identifies this consumer as part of a consumer group.
    // All instances with the same GroupId share the partition load.
    GroupId = GROUP_ID,

    // AutoOffsetReset:
    //   Latest   – start from the newest messages (ignore history)
    //   Earliest – replay all messages from the beginning
    AutoOffsetReset = AutoOffsetReset.Latest,

    // EnableAutoCommit: automatically commit the offset after Consume()
    EnableAutoCommit = true
};

// ── CancellationToken – allows graceful Ctrl+C exit ──────────
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;        // Prevent immediate process kill
    cts.Cancel();           // Signal the consume loop to stop
};

// ── Build and use the Consumer ───────────────────────────────
// Key   = Ignore (we did not set a key when producing)
// Value = string (the chat message text)
using var consumer = new ConsumerBuilder<Ignore, string>(consumerConfig).Build();

// Subscribe to the topic – Kafka assigns partitions to this consumer
consumer.Subscribe(TOPIC);

Console.ForegroundColor = ConsoleColor.DarkGray;
Console.WriteLine($"  [{DateTime.Now:HH:mm:ss}] Subscribed to topic '{TOPIC}'");
Console.ResetColor();
Console.WriteLine();

try
{
    while (!cts.IsCancellationRequested)
    {
        try
        {
            // ── Consume a message ─────────────────────────────
            // Blocks for up to 1 second waiting for a message.
            // Returns null on timeout, or a ConsumeResult on success.
            var consumeResult = consumer.Consume(TimeSpan.FromSeconds(1));

            if (consumeResult?.Message?.Value is not null)
            {
                // ── Display the received message ──────────────
                string message   = consumeResult.Message.Value;
                int    partition = consumeResult.Partition.Value;
                long   offset    = consumeResult.Offset.Value;

                // Colour the message line
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"  {message}");

                // Show Kafka metadata in dark grey
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"    └─ Partition: {partition}  |  Offset: {offset}  |  " +
                                  $"Received: {DateTime.Now:HH:mm:ss}");
                Console.ResetColor();
                Console.WriteLine();
            }
        }
        catch (ConsumeException ex) when (!cts.IsCancellationRequested)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ✗ Consume error: {ex.Error.Reason}");
            Console.ResetColor();
        }
    }
}
catch (OperationCanceledException)
{
    // Normal exit via Ctrl+C
}
finally
{
    // ── Close gracefully ──────────────────────────────────────
    // Commit final offsets and leave the consumer group cleanly.
    consumer.Close();

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("  Consumer stopped. Offsets committed.");
    Console.ResetColor();
}
