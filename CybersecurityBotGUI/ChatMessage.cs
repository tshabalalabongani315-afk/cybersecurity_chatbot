namespace CybersecurityBotGUI
{
    public class ChatMessage
    {
        public string Text { get; set; }
        public bool IsUser { get; set; }  // true = user, false = bot
    }
}