using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows;
using Logic;
using Newtonsoft.Json;

namespace Chesses
{
    public enum MessageType
    {
        Chat,
        Move,
        GameState,
        PlayerInfo
    }

    public class NetworkMessage
    {
        public MessageType Type { get; set; }
        public string Data { get; set; }
        public string PlayerName { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class MoveData
    {
        public string MoveType { get; set; }
        public Position From { get; set; }
        public Position To { get; set; }
        public string PromotionType { get; set; }
    }

    public class ChatMessage
    {
        public string Player { get; set; }
        public string Message { get; set; }
        public DateTime Timestamp { get; set; }

        public ChatMessage(string player, string message)
        {
            Player = player;
            Message = message;
            Timestamp = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{Timestamp:HH:mm}] {Player}: {Message}";
        }
    }

    public class ChatService
    {
        private TcpListener server;
        private TcpClient client;
        private NetworkStream stream;
        private bool isServer;
        private Thread listenThread;
        private bool isRunning;

        public event Action<ChatMessage> MessageReceived;
        public event Action<string> ConnectionStatusChanged;
        public event Action<NetworkMessage> NetworkMessageReceived;

        public bool IsConnected => (client?.Connected == true) || (server != null);

        public void StartServer(string ip, int port)
        {
            try
            {
                server = new TcpListener(IPAddress.Parse(ip), port);
                server.Start();
                isServer = true;
                isRunning = true;

                ConnectionStatusChanged?.Invoke("Server started. Waiting for connection...");

                listenThread = new Thread(() =>
                {
                    try
                    {
                        client = server.AcceptTcpClient();
                        stream = client.GetStream();
                        ConnectionStatusChanged?.Invoke("Client connected!");
                        StartListening();
                    }
                    catch (Exception ex)
                    {
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            ConnectionStatusChanged?.Invoke($"Connection error: {ex.Message}");
                        });
                    }
                });
                listenThread.IsBackground = true;
                listenThread.Start();
            }
            catch (Exception ex)
            {
                ConnectionStatusChanged?.Invoke($"Failed to start server: {ex.Message}");
            }
        }

        public void ConnectToServer(string ip, int port)
        {
            try
            {
                client = new TcpClient();
                client.Connect(IPAddress.Parse(ip), port);
                stream = client.GetStream();
                isServer = false;
                isRunning = true;

                ConnectionStatusChanged?.Invoke("Connected to server!");
                StartListening();
            }
            catch (Exception ex)
            {
                ConnectionStatusChanged?.Invoke($"Failed to connect: {ex.Message}");
            }
        }

        private void StartListening()
        {
            Thread receiveThread = new Thread(() =>
            {
                byte[] buffer = new byte[4096];
                while (isRunning && client?.Connected == true)
                {
                    try
                    {
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                        if (bytesRead > 0)
                        {
                            string json = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                            var message = JsonConvert.DeserializeObject<NetworkMessage>(json);

                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                switch (message.Type)
                                {
                                    case MessageType.Chat:
                                        MessageReceived?.Invoke(new ChatMessage(message.PlayerName, message.Data));
                                        break;
                                    case MessageType.Move:
                                    case MessageType.GameState:
                                    case MessageType.PlayerInfo:
                                        NetworkMessageReceived?.Invoke(message);
                                        break;
                                }
                            });
                        }
                    }
                    catch
                    {
                        break;
                    }
                }
            });
            receiveThread.IsBackground = true;
            receiveThread.Start();
        }

        public void SendChatMessage(string message)
        {
            SendNetworkMessage(MessageType.Chat, message);
        }

        public void SendMove(MoveData move)
        {
            string moveJson = JsonConvert.SerializeObject(move);
            SendNetworkMessage(MessageType.Move, moveJson);
        }

        private void SendNetworkMessage(MessageType type, string data)
        {
            if (stream?.CanWrite == true)
            {
                try
                {
                    var message = new NetworkMessage
                    {
                        Type = type,
                        Data = data,
                        PlayerName = "Player", // Можно добавить имя игрока
                        Timestamp = DateTime.Now
                    };

                    string json = JsonConvert.SerializeObject(message);
                    byte[] bytes = Encoding.UTF8.GetBytes(json);
                    stream.Write(bytes, 0, bytes.Length);
                }
                catch (Exception ex)
                {
                    ConnectionStatusChanged?.Invoke($"Failed to send message: {ex.Message}");
                }
            }
        }

        public void Disconnect()
        {
            isRunning = false;
            stream?.Close();
            client?.Close();
            server?.Stop();
            ConnectionStatusChanged?.Invoke("Disconnected");
        }
    }
}