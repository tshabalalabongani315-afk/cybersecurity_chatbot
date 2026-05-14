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
        private ResponseHandler responder;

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

        private void EnableChat()
        {
            UserInputTextBox.IsEnabled = true;
            SendButton.IsEnabled = true;
            UserInputTextBox.Focus();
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

            ChatListBox.Items.Clear();
            ChatListBox.Items.Add($"Bot: Welcome, {userName}! How can I help you today?");

            // Disable name input and enable chat area
            NameTextBox.IsEnabled = false;
            SubmitNameButton.IsEnabled = false;
            NameInputBorder.Visibility = Visibility.Collapsed; // hide the name input area (optional)

            EnableChat();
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

            // Get bot response using ResponseHandler
            string botReply = responder.GetResponse(userMessage);
            ChatListBox.Items.Add($"Bot: {botReply}");

            // Clear input and refocus
            UserInputTextBox.Clear();
            UserInputTextBox.Focus();

            // Scroll to bottom of chat list (optional)
            ChatListBox.ScrollIntoView(ChatListBox.Items[ChatListBox.Items.Count - 1]);
        }
    }