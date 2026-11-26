using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace YMH219_ChatApp;

public class ConnectedClient
{
    public TcpClient Client { get; set; }
    public string Username { get; set; }
    public string EndPoint { get; set; }
    public DateTime ConnectTime { get; set; }
    public StreamWriter Writer { get; set; }

    public ConnectedClient(TcpClient client, string username, StreamWriter writer)
    {
        Client = client;
        Username = username;
        EndPoint = client.Client.RemoteEndPoint?.ToString() ?? "Bilinmiyor";
        ConnectTime = DateTime.Now;
        Writer = writer;
    }
}

public class ChatServer
{
    private TcpListener? listener;
    private CancellationTokenSource? cts;
    private readonly List<ConnectedClient> clients = new();
    private readonly object lockObj = new();

    public bool IsRunning { get; private set; }
    public int Port { get; private set; }

    
    public event Action<string>? LogMessage;
    public event Action<List<ConnectedClient>>? ClientListChanged;

    public async Task StartAsync(int port)
    {
        if (IsRunning) return;

        Port = port;
        cts = new CancellationTokenSource();
        listener = new TcpListener(IPAddress.Any, port);
        listener.Start();
        IsRunning = true;

        LogMessage?.Invoke($"[SUNUCU] Port {port} üzerinde dinleme başlatıldı.");

        try
        {
            while (!cts.Token.IsCancellationRequested)
            {
                TcpClient tcpClient = await listener.AcceptTcpClientAsync(cts.Token);
                _ = HandleNewClientAsync(tcpClient);
            }
        }
        catch (OperationCanceledException)
        {
            
        }
        catch (Exception ex)
        {
            LogMessage?.Invoke($"[HATA] Sunucu dinleme hatası: {ex.Message}");
        }
        finally
        {
            Stop();
        }
    }

    private async Task HandleNewClientAsync(TcpClient tcpClient)
    {
        ConnectedClient? connectedClient = null;
        try
        {
            NetworkStream stream = tcpClient.GetStream();
            StreamReader reader = new StreamReader(stream, Encoding.UTF8);
            StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

            
            string? firstLine = await reader.ReadLineAsync();
            ChatMessage? joinMsg = ChatMessage.FromPacket(firstLine ?? "");

            string username = joinMsg?.Sender ?? "Anonim_" + new Random().Next(100, 999);

            connectedClient = new ConnectedClient(tcpClient, username, writer);

            lock (lockObj)
            {
                clients.Add(connectedClient);
            }

            LogMessage?.Invoke($"[BAĞLANDI] {username} ({connectedClient.EndPoint}) bağlandı.");
            NotifyClientList();

            
            await BroadcastAsync(new ChatMessage("SİSTEM", $"{username} sohbete katıldı.", "JOIN"));

            
            while (tcpClient.Connected)
            {
                string? line = await reader.ReadLineAsync();
                if (line == null) break;

                ChatMessage? msg = ChatMessage.FromPacket(line);
                if (msg != null)
                {
                    LogMessage?.Invoke($"[MESAJ] {msg.Sender}: {msg.Content}");
                    await BroadcastAsync(msg);
                }
            }
        }
        catch (Exception)
        {
            
        }
        finally
        {
            if (connectedClient != null)
            {
                lock (lockObj)
                {
                    clients.Remove(connectedClient);
                }
                LogMessage?.Invoke($"[AYRILDI] {connectedClient.Username} bağlantıyı kesti.");
                NotifyClientList();
                _ = BroadcastAsync(new ChatMessage("SİSTEM", $"{connectedClient.Username} sohbetten ayrıldı.", "LEAVE"));
                connectedClient.Client.Close();
            }
        }
    }

    public async Task BroadcastAsync(ChatMessage msg)
    {
        string packet = msg.ToPacket();
        List<ConnectedClient> clientSnapshot;
        lock (lockObj)
        {
            clientSnapshot = new List<ConnectedClient>(clients);
        }

        foreach (var c in clientSnapshot)
        {
            try
            {
                await c.Writer.WriteLineAsync(packet);
            }
            catch
            {
                
            }
        }
    }

    private void NotifyClientList()
    {
        List<ConnectedClient> listCopy;
        lock (lockObj)
        {
            listCopy = new List<ConnectedClient>(clients);
        }
        ClientListChanged?.Invoke(listCopy);
    }

    public void Stop()
    {
        if (!IsRunning) return;

        IsRunning = false;
        cts?.Cancel();
        listener?.Stop();

        lock (lockObj)
        {
            foreach (var c in clients)
            {
                try { c.Client.Close(); } catch { }
            }
            clients.Clear();
        }

        NotifyClientList();
        LogMessage?.Invoke("[SUNUCU] Sunucu durduruldu.");
    }
}