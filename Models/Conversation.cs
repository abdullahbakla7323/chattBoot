using System;
using System.Collections.Generic;

namespace optimus.Models
{
    public class Conversation
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public List<Message> Messages { get; set; }
        public DateTime CreatedAt { get; set; }

        public Conversation(string title)
        {
            Id = Guid.NewGuid().ToString();
            Title = title;
            Messages = new List<Message>();
            CreatedAt = DateTime.Now;
        }
    }
}
