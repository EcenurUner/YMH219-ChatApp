using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace YMH219_ChatApp;

public class ChatClient
{
    private TcpClient? client;
    private NetworkStream? stream;
    private StreamReader? reader;
    private StreamWriter? writer;
    private CancellationTokenSource? cts;

    public bool IsConnected => client != null && client.Connected;
    public string Username { get; private set; } = "Kullanici";

    public event Action<ChatMessage>? MessageReceived;
    public event Action? Connected;
    public event Action? Disconnected;
    public event Action<string>? ErrorOccurred;

    public async Task<bool> ConnectAsync(string host, int port, string username)
    {
        if (IsConnected) return true;

        Username = string.IsNullOrWhiteSpace(username) ? "Kullanici" : username.Trim();
        cts = new CancellationTokenSource();

        try
        {
            client = new TcpClient();
            await client.ConnectAsync(host, port);

            stream = client.GetStream();
            reader = new StreamReader(stream, Encoding.UTF8);
            writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

            
            ChatMessage joinMsg = new ChatMessage(Username, $"{Username} katıldı", "JOIN");
            await writer.WriteLineAsync(joinMsg.ToPacket());

            Connected?.Invoke();

            
            _ = ReceiveMessagesAsync();
            return true;
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"Bağlantı hatası: {ex.Message}");
            Disconnect();
            return false;
        }
    }

    private async Task ReceiveMessagesAsync()
    {
        try
        {
            while (IsConnected && reader != null && !cts!.Token.IsCancellationRequested)
            {
                string? line = await reader.ReadLineAsync();
                if (line == null) break;

                ChatMessage? msg = ChatMessage.FromPacket(line);
                if (msg != null)
                {
                    MessageReceived?.Invoke(msg);
                }
            }
        }
        catch
        {
            
        }
        finally
        {
            Disconnect();
        }
    }

    public async Task<bool> SendMessageAsync(string text)
    {
        if (!IsConnected || writer == null || string.IsNullOrWhiteSpace(text)) return false;

        try
        {
            ChatMessage msg = new ChatMessage(Username, text.Trim(), "MSG");
            await writer.WriteLineAsync(msg.ToPacket());
            return true;
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"Mesaj gönderilemedi: {ex.Message}");
            return false;
        }
    }

    public void Disconnect()
    {
        if (!IsConnected && client == null) return;

        try
        {
            cts?.Cancel();
            stream?.Close();
            client?.Close();
        }
        catch { }
        finally
        {
            client = null;
            stream = null;
            reader = null;
            writer = null;
            Disconnected?.Invoke();
        }
    }
}