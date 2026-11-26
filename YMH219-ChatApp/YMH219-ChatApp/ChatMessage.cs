using System;

namespace YMH219_ChatApp;

public class ChatMessage
{
    public string Sender { get; set; }
    public string Content { get; set; }
    public DateTime Timestamp { get; set; }
    public string MessageType { get; set; } 
    public ChatMessage(string sender, string content, string messageType = "MSG")
    {
        Sender = sender;
        Content = content;
        Timestamp = DateTime.Now;
        MessageType = messageType;
    }

   
    public string ToPacket()
    {
        return $"{MessageType}:::{Sender}:::{Timestamp:yyyy-MM-dd HH:mm:ss}:::{Content}";
    }

    
    public static ChatMessage? FromPacket(string packet)
    {
        if (string.IsNullOrWhiteSpace(packet)) return null;

        string[] parts = packet.Split(new[] { ":::" }, 4, StringSplitOptions.None);
        if (parts.Length < 4) return null;

        ChatMessage msg = new ChatMessage(parts[1], parts[3], parts[0]);
        if (DateTime.TryParse(parts[2], out DateTime dt))
        {
            msg.Timestamp = dt;
        }
        return msg;
    }

    
    public override string ToString()
    {
        if (MessageType == "SYSTEM" || MessageType == "JOIN" || MessageType == "LEAVE")
        {
            return $"[{Timestamp:HH:mm:ss}] 🔔 {Content}";
        }
        return $"[{Timestamp:HH:mm:ss}] {Sender}: {Content}";
    }
}
