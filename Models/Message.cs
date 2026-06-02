using System;

namespace optimus.Models
{
    public enum MessageSender
    {
        User,
        Bot
    }

    public class Message
    {
        public string Content { get; set; }
        public MessageSender Sender { get; set; }
        public DateTime Timestamp { get; set; }

        public Message(string content, MessageSender sender)
        {
            Content = content;
            Sender = sender;
            Timestamp = DateTime.Now;
        }
    }
}
