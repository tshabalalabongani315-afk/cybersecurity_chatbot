using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CybersecurityBotGUI
{
    public class ConversationEntry
    {
        public DateTime Timestamp { get; set; }
        public string UserMessage { get; set; }
        public string BotResponse { get; set; }
    }
}
