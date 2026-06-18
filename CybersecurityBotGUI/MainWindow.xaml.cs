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
        private DatabaseHelper dbHelper = new DatabaseHelper();
        private List<TaskItem> currentTasks = new List<TaskItem>();
        private TaskItem selectedTask = null;
        private List<ConversationEntry> conversationHistory = new List<ConversationEntry>();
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
            AddConversationEntry("(Initial welcome)", $"Welcome, {userName}! How can I help you today?");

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
        private void AddConversationEntry(string userMsg, string botMsg)
        {
            conversationHistory.Add(new ConversationEntry
            {
                Timestamp = DateTime.Now,
                UserMessage = userMsg,
                BotResponse = botMsg
            });
        }

        private string BuildHistoryString()
        {
            if (conversationHistory.Count == 0)
                return "We haven't had a conversation yet. Ask me something about cybersecurity!";

            // Show the latest 10 entries (so the log doesn't get too long)
            var lastEntries = conversationHistory.Skip(Math.Max(0, conversationHistory.Count - 10)).ToList();

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("📋 Here's a summary of our conversation (latest 10 entries):");
            sb.AppendLine("--------------------------------------------------");
            int count = 1;
            foreach (var entry in lastEntries)
            {
                sb.AppendLine($"{count}. You: {entry.UserMessage}");
                sb.AppendLine($"   Bot: {entry.BotResponse}");
                sb.AppendLine();
                count++;
            }
            return sb.ToString();
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string userMessage = UserInputTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(userMessage))
                return;

            chatMessages.Add(new ChatMessage { Text = userMessage, IsUser = true });

            // Check for history command
            if (userMessage.ToLower().Contains("show history") ||
                userMessage.ToLower().Contains("what did we talk about") ||
                userMessage.ToLower().Contains("what have you done") ||
                userMessage.ToLower().Contains("show log"))
            {
                string historyText = BuildHistoryString();
                chatMessages.Add(new ChatMessage { Text = historyText, IsUser = false });
                ScrollChatToBottom();
                UserInputTextBox.Clear();
                UserInputTextBox.Focus();
                return;
            }

            string botReply = responder.GetResponse(userMessage);
            chatMessages.Add(new ChatMessage { Text = botReply, IsUser = false });

            // Store conversation
            AddConversationEntry(userMessage, botReply);

            ScrollChatToBottom();
            UserInputTextBox.Clear();
            UserInputTextBox.Focus();
        }

        private void RefreshTaskList()
        {
            currentTasks = dbHelper.GetAllTasks();
            TaskListBox.Items.Clear();
            foreach (var task in currentTasks)
            {
                string status = task.IsCompleted ? "✅" : "⏳";
                string reminder = task.ReminderDate.HasValue ? task.ReminderDate.Value.ToShortDateString() : "No reminder";
                string display = $"{status} {task.Title} - {reminder}";
                TaskListBox.Items.Add(new { Task = task, DisplayText = display });
            }
        }
        private void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            string title = TaskTitleTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Task title is required.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var task = new TaskItem
            {
                Title = title,
                Description = TaskDescriptionTextBox.Text.Trim(),
                ReminderDate = TaskReminderDatePicker.SelectedDate
            };

            dbHelper.AddTask(task);
            RefreshTaskList();
            ClearTaskForm();
            MessageBox.Show("Task added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ClearTaskForm()
        {
            TaskTitleTextBox.Clear();
            TaskDescriptionTextBox.Clear();
            TaskReminderDatePicker.SelectedDate = null;
        }

        private void CompleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a task first.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var selected = (dynamic)TaskListBox.SelectedItem;
            var task = selected.Task as TaskItem;
            if (task.IsCompleted)
            {
                MessageBox.Show("This task is already completed.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            dbHelper.MarkTaskAsCompleted(task.Id);
            RefreshTaskList();
            MessageBox.Show("Task marked as completed!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DeleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a task first.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var selected = (dynamic)TaskListBox.SelectedItem;
            var task = selected.Task as TaskItem;
            var result = MessageBox.Show($"Are you sure you want to delete '{task.Title}'?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                dbHelper.DeleteTask(task.Id);
                RefreshTaskList();
                MessageBox.Show("Task deleted.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}