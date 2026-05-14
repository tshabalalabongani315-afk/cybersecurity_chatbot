using System.Windows;
using System.Linq;
using System.Windows.Input;
using System.Collections.ObjectModel;

// Part 2 

namespace CybersecurityBotGUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>

    public partial class MainWindow : Window
    {
        private ObservableCollection<ChatMessage> chatMessages = new ObservableCollection<ChatMessage>();
        private AudioPlayer audioPlayer = new AudioPlayer();
        private string userName = "";
        private ResponseHandler responder;

        public MainWindow()
        {
            InitializeComponent();
            ChatListBox.ItemsSource = chatMessages;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Play voice greeting
            audioPlayer.PlayGreeting();

            // Display ASCII art
            DisplayAsciiArt();
        }

        private void DisplayAsciiArt()
        {
            string ascii = @"
                              +======================================================================================+
                              |                                                                                      |
                              |       ██████╗██╗   ██╗██████╗ ███████╗██████╗ ███████╗ ██████╗██╗   ██╗██████╗       |
                              |      ██╔════╝╚██╗ ██╔╝██╔══██╗██╔════╝██╔══██╗██╔════╝██╔════╝╚██╗ ██╔╝██╔══██╗      |
                              |      ██║      ╚████╔╝ ██████╔╝█████╗  ██████╔╝███████╗██║      ╚████╔╝ ██████╔╝      |
                              |      ██║       ╚██╔╝  ██╔══██╗██╔══╝  ██╔══██╗╚════██║██║       ╚██╔╝  ██╔══██╗      |
                              |      ╚██████╗   ██║   ██████╔╝███████╗██║  ██║███████║╚██████╗   ██║   ██████╔╝      |
                              |      ╚═════╝   ╚═╝   ╚═════╝ ╚══════╝╚═╝  ╚═╝╚══════╝ ╚═════╝   ╚═╝   ╚═════╝        |
                              |                                                                                      |
                              |                       🔐  CYBERSECURITY AWARENESS BOT  🔐                            |
                              |                   Protecting South African Citizens Online                           |
                              |                                                                                      |
                              +======================================================================================+";
            AsciiArtTextBlock.Text = ascii;
        }

        private void EnableChat()
        {
            UserInputTextBox.IsEnabled = true;
            SendButton.IsEnabled = true;
            ClearChatButton.IsEnabled = true;
            UserInputTextBox.Focus();
        }

        private void ScrollChatToBottom()
        {
            if (ChatListBox.Items.Count > 0)
            {
                ChatListBox.ScrollIntoView(ChatListBox.Items[ChatListBox.Items.Count - 1]);
            }
        }

        private void SubmitNameButton_Click(object sender, RoutedEventArgs e)
        {
            string input = NameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Name cannot be empty.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (input.Any(char.IsDigit))
            {
                MessageBox.Show("Name cannot contain numbers.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            userName = input;

            // Instantiate the response handler
            responder = new ResponseHandler(userName);

            chatMessages.Clear();
            chatMessages.Add(new ChatMessage { Text = $"Welcome, {userName}! How can I help you today?", IsUser = false });

            // Disable name input and enable chat area
            NameTextBox.IsEnabled = false;
            SubmitNameButton.IsEnabled = false;
            NameInputBorder.Visibility = Visibility.Collapsed; // hide the name input area (optional)

            EnableChat();
            ScrollChatToBottom();
        }

        private void ClearChatButton_Click(object sender, RoutedEventArgs e)
        {
            chatMessages.Clear();
        }

        private void UserInputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendButton_Click(sender, e);
            }
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string userMessage = UserInputTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(userMessage))
                return;

            // Add user message
            chatMessages.Add(new ChatMessage { Text = userMessage, IsUser = true });

            // Get bot response
            string botReply = responder.GetResponse(userMessage);
            chatMessages.Add(new ChatMessage { Text = botReply, IsUser = false });

            // Clear input and refocus
            UserInputTextBox.Clear();
            UserInputTextBox.Focus();

            ScrollChatToBottom();
        }
    }
}