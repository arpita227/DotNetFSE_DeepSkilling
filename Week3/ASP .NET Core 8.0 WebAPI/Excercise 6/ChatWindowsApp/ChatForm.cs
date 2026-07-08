// ============================================================
// ChatForm.cs  –  Exercise 6  (Kafka Windows Forms Chat)
// ============================================================
//
// CONCEPTS DEMONSTRATED:
//
//  ① Kafka Producer (Confluent.Kafka)
//     – Sends chat messages to topic "chat-messages" when the
//       user clicks Send or presses Enter.
//
//  ② Kafka Consumer (Confluent.Kafka)
//     – Runs on a background thread (Task.Run) to continuously
//       poll for new messages without blocking the UI thread.
//
//  ③ Cross-thread UI update
//     – Consumer messages arrive on a background thread.
//       BeginInvoke() marshals the UI update back to the UI thread.
//
//  ④ CancellationToken
//     – Signals the background consumer loop to stop when the
//       form closes, ensuring a clean consumer.Close() call.
//
//  ⑤ Multiple Client Instances
//     – Run multiple copies of ChatWindowsApp.exe.
//       Each is an independent consumer in the same group.
//       Every instance sees all messages (because they use
//       different GroupIds derived from a Guid).
// ============================================================

using Confluent.Kafka;
using System.Drawing;
using System.Windows.Forms;

namespace ChatWindowsApp
{
    public class ChatForm : Form
    {
        // ── Kafka settings ────────────────────────────────────
        private const string KAFKA_BOOTSTRAP = "localhost:9092";
        private const string TOPIC           = "chat-messages";

        // ── Kafka clients ──────────────────────────────────────
        private IProducer<Null, string>? _producer;
        private IConsumer<Ignore, string>? _consumer;
        private CancellationTokenSource _cts = new();

        // ── UI Controls ───────────────────────────────────────
        private RichTextBox  _chatBox      = null!;
        private TextBox      _messageInput = null!;
        private TextBox      _usernameBox  = null!;
        private Button       _sendButton   = null!;
        private Button       _connectBtn   = null!;
        private Label        _statusLabel  = null!;
        private Panel        _topPanel     = null!;
        private Panel        _bottomPanel  = null!;

        // ── State ──────────────────────────────────────────────
        private string _username  = "User";
        private bool   _connected = false;

        // ── Color palette ─────────────────────────────────────
        private static readonly Color BG_DARK    = Color.FromArgb(30, 30, 46);
        private static readonly Color BG_PANEL   = Color.FromArgb(49, 50, 68);
        private static readonly Color BG_INPUT   = Color.FromArgb(69, 71, 90);
        private static readonly Color ACCENT     = Color.FromArgb(137, 180, 250);
        private static readonly Color GREEN_OK   = Color.FromArgb(166, 227, 161);
        private static readonly Color RED_ERR    = Color.FromArgb(243, 139, 168);
        private static readonly Color TEXT_MAIN  = Color.FromArgb(205, 214, 244);
        private static readonly Color TEXT_DIM   = Color.FromArgb(108, 112, 134);
        private static readonly Color SEND_BG    = Color.FromArgb(137, 180, 250);
        private static readonly Color SEND_FG    = Color.FromArgb(30, 30, 46);

        public ChatForm()
        {
            BuildUI();
        }

        // =============================================================
        // BUILD UI  –  constructs all controls programmatically
        // (no Designer.cs file needed)
        // =============================================================
        private void BuildUI()
        {
            // ── Form setup ────────────────────────────────────────────
            Text            = "Kafka Chat – Windows Client";
            Size            = new Size(720, 560);
            MinimumSize     = new Size(600, 480);
            BackColor       = BG_DARK;
            ForeColor       = TEXT_MAIN;
            Font            = new Font("Segoe UI", 10f);
            StartPosition   = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;

            // ── TOP PANEL – connection controls ───────────────────────
            _topPanel = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 60,
                BackColor = BG_PANEL,
                Padding   = new Padding(10, 10, 10, 10)
            };

            var lblTitle = new Label
            {
                Text      = "🟢 Kafka Chat",
                Font      = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = ACCENT,
                AutoSize  = true,
                Location  = new Point(12, 16)
            };

            var lblUser = new Label
            {
                Text      = "Name:",
                ForeColor = TEXT_DIM,
                AutoSize  = true,
                Location  = new Point(190, 20)
            };

            _usernameBox = new TextBox
            {
                Text        = "User1",
                BackColor   = BG_INPUT,
                ForeColor   = TEXT_MAIN,
                BorderStyle = BorderStyle.FixedSingle,
                Width       = 110,
                Location    = new Point(240, 17),
                Font        = new Font("Segoe UI", 10f)
            };

            _connectBtn = new Button
            {
                Text      = "Connect",
                Location  = new Point(365, 15),
                Width     = 90,
                Height    = 30,
                BackColor = GREEN_OK,
                ForeColor = Color.FromArgb(30, 30, 46),
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            _connectBtn.FlatAppearance.BorderSize = 0;
            _connectBtn.Click += ConnectButton_Click;

            _statusLabel = new Label
            {
                Text      = "● Disconnected",
                ForeColor = RED_ERR,
                AutoSize  = true,
                Location  = new Point(470, 20),
                Font      = new Font("Segoe UI", 9f)
            };

            _topPanel.Controls.AddRange(new Control[]
                { lblTitle, lblUser, _usernameBox, _connectBtn, _statusLabel });

            // ── CHAT DISPLAY – RichTextBox ────────────────────────────
            _chatBox = new RichTextBox
            {
                Dock      = DockStyle.Fill,
                BackColor = BG_DARK,
                ForeColor = TEXT_MAIN,
                BorderStyle = BorderStyle.None,
                ReadOnly    = true,
                ScrollBars  = RichTextBoxScrollBars.Vertical,
                Font        = new Font("Cascadia Code", 10f),
                Padding     = new Padding(10)
            };

            // ── BOTTOM PANEL – message input ──────────────────────────
            _bottomPanel = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 60,
                BackColor = BG_PANEL,
                Padding   = new Padding(10, 12, 10, 12)
            };

            _messageInput = new TextBox
            {
                BackColor   = BG_INPUT,
                ForeColor   = TEXT_MAIN,
                BorderStyle = BorderStyle.FixedSingle,
                Font        = new Font("Segoe UI", 11f),
                Dock        = DockStyle.Fill,
                Enabled     = false
            };
            _messageInput.KeyDown += MessageInput_KeyDown;

            _sendButton = new Button
            {
                Text      = "Send ➤",
                Dock      = DockStyle.Right,
                Width     = 90,
                BackColor = SEND_BG,
                ForeColor = SEND_FG,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor    = Cursors.Hand,
                Enabled   = false
            };
            _sendButton.FlatAppearance.BorderSize = 0;
            _sendButton.Click += SendButton_Click;

            _bottomPanel.Controls.Add(_messageInput);
            _bottomPanel.Controls.Add(_sendButton);

            // ── Layout order (important for DockStyle) ────────────────
            Controls.Add(_chatBox);
            Controls.Add(_bottomPanel);
            Controls.Add(_topPanel);

            // ── Welcome text ──────────────────────────────────────────
            AppendSystemMessage("Welcome to Kafka Chat!");
            AppendSystemMessage($"Broker : {KAFKA_BOOTSTRAP}");
            AppendSystemMessage($"Topic  : {TOPIC}");
            AppendSystemMessage("Enter your name and click Connect to start.");
            AppendSystemMessage(new string('─', 52));

            FormClosing += ChatForm_FormClosing;
        }

        // =============================================================
        // CONNECT  –  initialises Kafka Producer & Consumer
        // =============================================================
        private void ConnectButton_Click(object? sender, EventArgs e)
        {
            if (_connected)
            {
                Disconnect();
                return;
            }

            _username = _usernameBox.Text.Trim();
            if (string.IsNullOrEmpty(_username)) _username = "Anonymous";

            try
            {
                // ── Build Kafka Producer ──────────────────────────────
                var producerConfig = new ProducerConfig
                {
                    BootstrapServers      = KAFKA_BOOTSTRAP,
                    Acks                  = Acks.Leader,
                    MessageSendMaxRetries = 3
                };
                _producer = new ProducerBuilder<Null, string>(producerConfig).Build();

                // ── Build Kafka Consumer ──────────────────────────────
                // Each form instance gets a unique GroupId (Guid) so that
                // ALL messages are delivered to ALL open client windows –
                // i.e. messages are NOT load-balanced between instances.
                var consumerConfig = new ConsumerConfig
                {
                    BootstrapServers = KAFKA_BOOTSTRAP,
                    GroupId          = $"chat-winforms-{Guid.NewGuid()}",
                    AutoOffsetReset  = AutoOffsetReset.Latest,
                    EnableAutoCommit = true
                };
                _consumer = new ConsumerBuilder<Ignore, string>(consumerConfig).Build();
                _consumer.Subscribe(TOPIC);

                // ── Start background consumer loop ────────────────────
                _cts = new CancellationTokenSource();
                Task.Run(() => ConsumeLoop(_cts.Token));

                // ── Update UI state ───────────────────────────────────
                _connected = true;
                _connectBtn.Text      = "Disconnect";
                _connectBtn.BackColor = RED_ERR;
                _statusLabel.Text     = $"● Connected as {_username}";
                _statusLabel.ForeColor = GREEN_OK;
                _messageInput.Enabled = true;
                _sendButton.Enabled   = true;
                _usernameBox.Enabled  = false;
                _messageInput.Focus();

                AppendSystemMessage(new string('─', 52));
                AppendSystemMessage($"Connected as '{_username}'. Listening for messages...");
                AppendSystemMessage(new string('─', 52));
            }
            catch (Exception ex)
            {
                AppendSystemMessage($"ERROR connecting to Kafka: {ex.Message}");
                MessageBox.Show($"Could not connect to Kafka broker at {KAFKA_BOOTSTRAP}.\n\n" +
                                $"Ensure Zookeeper and Kafka are running.\n\nError: {ex.Message}",
                                "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =============================================================
        // DISCONNECT  –  stop consumer, flush producer
        // =============================================================
        private void Disconnect()
        {
            _cts.Cancel();
            try
            {
                _producer?.Flush(TimeSpan.FromSeconds(3));
                _producer?.Dispose();
                _consumer?.Close();
                _consumer?.Dispose();
            }
            catch { /* ignore disposal errors */ }

            _producer   = null;
            _consumer   = null;
            _connected  = false;

            _connectBtn.Text       = "Connect";
            _connectBtn.BackColor  = GREEN_OK;
            _statusLabel.Text      = "● Disconnected";
            _statusLabel.ForeColor = RED_ERR;
            _messageInput.Enabled  = false;
            _sendButton.Enabled    = false;
            _usernameBox.Enabled   = true;

            AppendSystemMessage(new string('─', 52));
            AppendSystemMessage("Disconnected.");
        }

        // =============================================================
        // BACKGROUND CONSUMER LOOP  –  runs on a Task thread
        //
        // Continuously polls Kafka for new messages.
        // Uses BeginInvoke() to marshal UI updates to the UI thread.
        // =============================================================
        private void ConsumeLoop(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        // Poll up to 500ms for a new message
                        var result = _consumer?.Consume(TimeSpan.FromMilliseconds(500));

                        if (result?.Message?.Value is not null)
                        {
                            string msg       = result.Message.Value;
                            int    partition = result.Partition.Value;
                            long   offset    = result.Offset.Value;

                            // Marshal back to the UI thread
                            BeginInvoke(() => AppendChatMessage(msg, partition, offset));
                        }
                    }
                    catch (ConsumeException ex) when (!token.IsCancellationRequested)
                    {
                        BeginInvoke(() =>
                            AppendSystemMessage($"Consume error: {ex.Error.Reason}"));
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Normal cancellation – exit silently
            }
        }

        // =============================================================
        // SEND MESSAGE  –  publish to Kafka topic
        // =============================================================
        private async void SendButton_Click(object? sender, EventArgs e)
        {
            await SendMessageAsync();
        }

        private void MessageInput_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;  // Prevent beep
                _ = SendMessageAsync();
            }
        }

        private async Task SendMessageAsync()
        {
            if (_producer is null || !_connected) return;

            string text = _messageInput.Text.Trim();
            if (string.IsNullOrEmpty(text)) return;

            _messageInput.Clear();

            string timestamp  = DateTime.Now.ToString("HH:mm:ss");
            string chatMessage = $"[{timestamp}] {_username}: {text}";

            try
            {
                var deliveryResult = await _producer.ProduceAsync(
                    TOPIC,
                    new Message<Null, string> { Value = chatMessage });

                // Small delivery confirmation in the chat window
                AppendDeliveryAck(deliveryResult.Partition.Value,
                                  deliveryResult.Offset.Value);
            }
            catch (ProduceException<Null, string> ex)
            {
                AppendSystemMessage($"Send error: {ex.Error.Reason}");
            }
        }

        // =============================================================
        // UI HELPERS  –  append styled text to the RichTextBox
        // =============================================================

        private void AppendChatMessage(string message, int partition, long offset)
        {
            // Determine colour: own messages in accent blue, others in white
            bool isOwn = message.Contains($"] {_username}:");
            Color msgColor = isOwn ? ACCENT : TEXT_MAIN;

            _chatBox.SelectionStart  = _chatBox.TextLength;
            _chatBox.SelectionLength = 0;
            _chatBox.SelectionColor  = msgColor;
            _chatBox.AppendText(message + Environment.NewLine);

            // Dim metadata line
            _chatBox.SelectionColor = TEXT_DIM;
            _chatBox.AppendText($"  └─ partition={partition} offset={offset}" +
                                 Environment.NewLine);
            _chatBox.SelectionColor = TEXT_MAIN;
            _chatBox.ScrollToCaret();
        }

        private void AppendSystemMessage(string message)
        {
            _chatBox.SelectionStart  = _chatBox.TextLength;
            _chatBox.SelectionLength = 0;
            _chatBox.SelectionColor  = TEXT_DIM;
            _chatBox.AppendText(message + Environment.NewLine);
            _chatBox.SelectionColor  = TEXT_MAIN;
            _chatBox.ScrollToCaret();
        }

        private void AppendDeliveryAck(int partition, long offset)
        {
            _chatBox.SelectionStart  = _chatBox.TextLength;
            _chatBox.SelectionLength = 0;
            _chatBox.SelectionColor  = Color.FromArgb(166, 227, 161);
            _chatBox.AppendText($"  ✓ Sent → partition={partition} offset={offset}" +
                                 Environment.NewLine);
            _chatBox.SelectionColor = TEXT_MAIN;
            _chatBox.ScrollToCaret();
        }

        // =============================================================
        // FORM CLOSING  –  clean up Kafka resources
        // =============================================================
        private void ChatForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_connected) Disconnect();
        }
    }
}
