// ============================================================
// ChatWindowsApp  –  Program.cs  (Exercise 6)
// ============================================================
// Entry point for the Kafka Windows Forms Chat Application.
// Launches the ChatForm which acts as both a Kafka Producer
// (sends messages) and a Consumer (receives messages in real time).
// ============================================================

using ChatWindowsApp;

Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(false);
Application.Run(new ChatForm());
