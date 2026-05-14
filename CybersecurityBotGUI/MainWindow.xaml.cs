using System.Windows;
using System.Linq;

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
            // Use the same ASCII art from your console UIHelper, but as a string.
            string ascii = @"
+###################################################################+
#                                                                   #
#   /$$$$$$  /$$     /$$ /$$$$$$$  /$$$$$$$$ /$$$$$$$   /$$$$$$   #
#  /$$__  $$|  $$   /$$//$$__  $$| $$_____/ | $$__  $$ /$$__  $$  #
# | $$  \__/ \  $$ /$$/ | $$  \ $$| $$      | $$  \ $$| $$  \ $$  #
# | $$        \  $$$$/  | $$$$$$$ | $$$$$   | $$$$$$$/ | $$  | $$  #
# | $$         \  $$/   | $$__  $$| $$__/   | $$__  $$ | $$  | $$  #
# | $$    $$    | $$    | $$  \ $$| $$      | $$  \ $$ | $$  | $$  #
# |  $$$$$$/    | $$    | $$$$$$$/| $$$$$$$$| $$  | $$|  $$$$$$/   #
#  \______/     |__/    |_______/ |________/|__/  |__/ \______/    #
#                                                                   #
#  /$$    /$$  /$$$$$$                                              #
# | $$   | $$ /$$__  $$                                             #
# | $$   | $$|__/  \ $$                                             #
# |  $$ / $$/  /$$$$$$/                                             #
#  \  $$ $$/  /$$____/                                              #
#   \  $$$/  | $$                                                   #
#    \  $$/  | $$$$$$$$                                             #
#     \_/    |________/                                             #
#                                                                   #
+###################################################################+";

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
    }
}