using System;

namespace CybersecurityBotGUI
{
    public class ActivityEntry
    {
        public DateTime Timestamp { get; set; }
        public string Description { get; set; }

        public override string ToString()
        {
            return $"[{Timestamp.ToShortTimeString()}] {Description}";
        }
    }
}