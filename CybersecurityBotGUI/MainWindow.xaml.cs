using System.Windows;
using System.Linq;
using System.Windows.Input;

// Part 2 

namespace CybersecurityBotGUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    
    public partial class MainWindow : Window
    {
        private AudioPlayer audioPlayer = new AudioPlayer();
        private string userName = "";
        public MainWindow()
        {
            InitializeComponent();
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

        private void SubmitNameButton_Click(object sender, RoutedEventArgs e)
        {
            string input = NameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Name cannot be empty.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // Reject names containing digits (numbers)
            if (System.Linq.Enumerable.Any(input, char.IsDigit))
            {
                MessageBox.Show("Name cannot contain numbers.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            userName = input;
            ChatListBox.Items.Clear();
            ChatListBox.Items.Add($"Bot: Welcome, {userName}! How can I help you today?");
            // Optionally, disable the name input controls after submission
            NameTextBox.IsEnabled = false;
            SubmitNameButton.IsEnabled = false;
        }

        private void EnableChat()
        {
            UserInputTextBox.IsEnabled = true;
            SendButton.IsEnabled = true;
            UserInputTextBox.Focus();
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

            // Add user message to chat
            ChatListBox.Items.Add($"You: {userMessage}");

            // TODO: Call ResponseHandler to get bot reply 
            string botReply = "I'm not fully implemented yet. Ask me about passwords, phishing, or safe browsing.";
            ChatListBox.Items.Add($"Bot: {botReply}");

            UserInputTextBox.Clear();
            UserInputTextBox.Focus();
        }
    }
}