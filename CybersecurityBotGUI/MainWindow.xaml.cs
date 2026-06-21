using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Text;


namespace CybersecurityBotGUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>

    public partial class MainWindow : Window
    {
        private List<ActivityEntry> activityLog = new List<ActivityEntry>();
        private QuizHelper quizHelper = new QuizHelper();
        private List<Button> optionButtons = new List<Button>();
        private bool quizAnswered = false;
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

            string taskResponse = ProcessTaskCommand(userMessage);
            if (taskResponse != null)
            {
                chatMessages.Add(new ChatMessage { Text = taskResponse, IsUser = false });
                AddConversationEntry(userMessage, taskResponse);
                ScrollChatToBottom();
                UserInputTextBox.Clear();
                UserInputTextBox.Focus();
                return;
            }

            if (userMessage.ToLower().Contains("show activity log") ||
                userMessage.ToLower().Contains("activity log") ||
                userMessage.ToLower().Contains("what have you done for me") ||
                userMessage.ToLower().Contains("show log"))
            {
                string logText = GetActivityLogString();
                chatMessages.Add(new ChatMessage { Text = logText, IsUser = false });
                AddConversationEntry(userMessage, logText);
                ScrollChatToBottom();
                UserInputTextBox.Clear();
                UserInputTextBox.Focus();
                return;
            }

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
            LogActivity($"Task added: '{task.Title}'");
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
            LogActivity($"Task completed: '{task.Title}'");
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
                LogActivity($"Task deleted: '{task.Title}'");
                RefreshTaskList();
                MessageBox.Show("Task deleted.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private string ProcessTaskCommand(string input)
        {
            string lower = input.ToLower().Trim();

            if (lower.StartsWith("add task"))
            {
                string taskTitle = input.Substring("add task".Length).Trim();
                if (string.IsNullOrWhiteSpace(taskTitle))
                {
                    return "Please specify a task title. Example: 'add task Enable 2FA'";
                }
                var task = new TaskItem
                {
                    Title = taskTitle,
                    Description = "",
                    ReminderDate = null
                };

                try
                {
                    dbHelper.AddTask(task);
                    return $"✅ Task '{taskTitle}' added successfully!";
                }
                catch (Exception ex)
                {
                    return $"❌ Error adding task: {ex.Message}";
                }
                dbHelper.AddTask(task);
                LogActivity($"Task added: '{taskTitle}'");
                return $"✅ Task '{taskTitle}' added successfully!";
            }
            if (lower.Contains("show tasks") || lower.Contains("list tasks"))
            {
                var tasks = dbHelper.GetAllTasks();
                if (tasks.Count == 0)
                {
                    return "📋 You have no tasks yet. Use 'add task <title>' to create one.";
                }

                string result = "📋 **Your Tasks:**\n";
                foreach (var t in tasks)
                {
                    string status = t.IsCompleted ? "✅" : "⏳";
                    string reminder = t.ReminderDate.HasValue ? $" (reminder: {t.ReminderDate.Value.ToShortDateString()})" : "";
                    result += $"{status} {t.Title}{reminder}\n";
                    if (!string.IsNullOrEmpty(t.Description))
                        result += $"   └ {t.Description}\n";
                }
                return result;
            }
            if (lower.StartsWith("complete task"))
            {
                string taskIdentifier = input.Substring("complete task".Length).Trim();
                if (string.IsNullOrWhiteSpace(taskIdentifier))
                {
                    return "Please specify a task title or ID to complete. Example: 'complete task Enable 2FA'";
                }

                var tasks = dbHelper.GetAllTasks();

                // Try to find by ID (if user typed a number)
                if (int.TryParse(taskIdentifier, out int id))
                {
                    var task = tasks.Find(t => t.Id == id);
                    if (task != null && !task.IsCompleted)
                    {
                        dbHelper.MarkTaskAsCompleted(task.Id);
                        return $"✅ Task '{task.Title}' marked as completed!";
                    }
                    else if (task != null && task.IsCompleted)
                    {
                        return $"ℹ️ Task '{task.Title}' is already completed.";
                    }
                    else
                    {
                        return $"❌ No task found with ID '{id}'.";
                    }
                }
                else
                {
                    // Try by title (case-insensitive)
                    var task = tasks.Find(t => t.Title.Equals(taskIdentifier, StringComparison.OrdinalIgnoreCase) && !t.IsCompleted);
                    if (task != null)
                    {
                        dbHelper.MarkTaskAsCompleted(task.Id);
                        return $"✅ Task '{task.Title}' marked as completed!";
                    }
                    else
                    {
                        // Check if already completed
                        var completedTask = tasks.Find(t => t.Title.Equals(taskIdentifier, StringComparison.OrdinalIgnoreCase) && t.IsCompleted);
                        if (completedTask != null)
                            return $"ℹ️ Task '{taskIdentifier}' is already completed.";
                        else
                            return $"❌ No pending task found with title '{taskIdentifier}'.";
                    }
                }
            }

            if (lower.StartsWith("delete task"))
            {
                string taskIdentifier = input.Substring("delete task".Length).Trim();
                if (string.IsNullOrWhiteSpace(taskIdentifier))
                {
                    return "Please specify a task title or ID to delete. Example: 'delete task Enable 2FA'";
                }

                var tasks = dbHelper.GetAllTasks();

                // Try by ID
                if (int.TryParse(taskIdentifier, out int id))
                {
                    var task = tasks.Find(t => t.Id == id);
                    if (task != null)
                    {
                        dbHelper.DeleteTask(task.Id);
                        LogActivity($"Task deleted: '{task.Title}'");
                        return $"🗑️ Task '{task.Title}' deleted.";
                    }
                    else
                    {
                        return $"❌ No task found with ID '{id}'.";
                    }
                }
                else
                {
                    // Try by title
                    var task = tasks.Find(t => t.Title.Equals(taskIdentifier, StringComparison.OrdinalIgnoreCase));
                    if (task != null)
                    {
                        dbHelper.DeleteTask(task.Id);
                        return $"🗑️ Task '{task.Title}' deleted.";
                    }
                    else
                    {
                        return $"❌ No task found with title '{taskIdentifier}'.";
                    }
                }
            }

            // Not a task command
            return null;
        }

        private void DisplayCurrentQuestion()
        {
            // Clear previous options
            QuizOptionsPanel.Children.Clear();
            optionButtons.Clear();

            var question = quizHelper.GetCurrentQuestion();
            if (question == null)
            {
                QuizQuestionText.Text = "Quiz finished!";
                QuizFeedbackText.Text = "";
                QuizNextButton.Visibility = Visibility.Collapsed;
                QuizRestartButton.Visibility = Visibility.Visible;
                UpdateQuizStats();
                return;
            }

            QuizQuestionText.Text = question.QuestionText;
            QuizFeedbackText.Text = "";

            // Create option buttons
            for (int i = 0; i < question.Options.Count; i++)
            {
                int index = i; // capture for closure
                Button btn = new Button
                {
                    Content = question.Options[i],
                    Tag = index,
                    Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x3E, 0x3E, 0x3E)),
                    Foreground = System.Windows.Media.Brushes.White,
                    BorderBrush = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x55, 0x55, 0x55)),
                    BorderThickness = new System.Windows.Thickness(1),
                    Margin = new System.Windows.Thickness(0, 5, 0, 5),
                    Padding = new System.Windows.Thickness(10, 8, 10, 8),
                    FontSize = 14,
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch,
                    Cursor = System.Windows.Input.Cursors.Hand
                };
                btn.Click += (s, e) => QuizOption_Click(s, e, index);
                QuizOptionsPanel.Children.Add(btn);
                optionButtons.Add(btn);
            }

            quizAnswered = false;
            QuizNextButton.Visibility = Visibility.Collapsed;
            QuizRestartButton.Visibility = Visibility.Collapsed;
            UpdateQuizStats();
        }
        private void UpdateQuizStats()
        {
            int total = quizHelper.GetTotalQuestions();
            int current = quizHelper.GetCurrentQuestionNumber() - 1;
            if (current < 0) current = 0;
            QuizProgressText.Text = $"Questions: {current} / {total}";
            QuizScoreText.Text = $"Score: {quizHelper.GetScore()}";
        }

        private void QuizOption_Click(object sender, RoutedEventArgs e, int selectedIndex)
        {
            if (quizAnswered) return;

            var question = quizHelper.GetCurrentQuestion();
            if (question == null) return;

            bool isCorrect = quizHelper.SubmitAnswer(selectedIndex);
            quizAnswered = true;

            // Highlight correct/incorrect answers
            for (int i = 0; i < optionButtons.Count; i++)
            {
                var btn = optionButtons[i];
                if (i == question.CorrectAnswerIndex)
                {
                    btn.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Green);
                }
                else if (i == selectedIndex && !isCorrect)
                {
                    btn.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Red);
                }
                btn.IsEnabled = true;
            }

            // Show feedback
            if (isCorrect)
            {
                QuizFeedbackText.Text = $"✅ Correct! {question.Explanation}";
                QuizFeedbackText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.LightGreen);
            }
            else
            {
                QuizFeedbackText.Text = $"❌ Incorrect. {question.Explanation}";
                QuizFeedbackText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.OrangeRed);
            }

            UpdateQuizStats();

            // Show Next button if more questions, else Show Restart
            if (quizHelper.IsQuizActive())
            {
                QuizNextButton.Visibility = Visibility.Visible;
                QuizNextButton.IsEnabled = true;
            }
            else
            {
                QuizNextButton.Visibility = Visibility.Collapsed;
                QuizRestartButton.Visibility = Visibility.Visible;
                // Display final score message
                int finalScore = quizHelper.GetScore();
                int total = quizHelper.GetTotalQuestions();
                LogActivity($"Quiz finished. Score: {finalScore}/{total}");
                string message = finalScore == total ? "🌟 Perfect score! You're a cybersecurity pro!" :
                                 finalScore >= total * 0.7 ? "👍 Great job! Keep learning!" :
                                 "📚 Good effort! Review the topics and try again.";
                QuizFeedbackText.Text += $"\n\n🏁 Quiz finished! Final score: {finalScore}/{total}. {message}";
                QuizFeedbackText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.LightSkyBlue);
            }
        }

        private void QuizStartButton_Click(object sender, RoutedEventArgs e)
        {
            quizHelper.StartQuiz();
            LogActivity("Quiz started");
            QuizStartButton.Visibility = Visibility.Collapsed;
            QuizNextButton.Visibility = Visibility.Collapsed;
            QuizRestartButton.Visibility = Visibility.Collapsed;
            DisplayCurrentQuestion();
        }

        private void QuizNextButton_Click(object sender, RoutedEventArgs e)
        {
            if (quizHelper.IsQuizActive())
            {
                DisplayCurrentQuestion();
            }
            else
            {
                QuizNextButton.Visibility = Visibility.Collapsed;
                QuizRestartButton.Visibility = Visibility.Visible;
            }
        }

        private void QuizRestartButton_Click(object sender, RoutedEventArgs e)
        {
            quizHelper.StartQuiz();
            QuizRestartButton.Visibility = Visibility.Collapsed;
            QuizNextButton.Visibility = Visibility.Collapsed;
            QuizFeedbackText.Text = "";
            QuizFeedbackText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.White);
            DisplayCurrentQuestion();
        }
        private void LogActivity(string description)
        {
            activityLog.Add(new ActivityEntry
            {
                Timestamp = DateTime.Now,
                Description = description
            });

            if (activityLog.Count > 100)
                activityLog.RemoveAt(0);
        }
        private string GetActivityLogString()
        {
            if (activityLog.Count == 0)
                return "📋 No activity recorded yet. Try adding a task or starting the quiz.";

            // Get the latest 10 entries
            var lastEntries = activityLog.Skip(Math.Max(0, activityLog.Count - 10)).ToList();

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("📋 **Recent Activity Log (last 10 actions):**");
            sb.AppendLine("--------------------------------------------------");
            int count = 1;
            foreach (var entry in lastEntries)
            {
                sb.AppendLine($"{count}. {entry.ToString()}");
                count++;
            }
            return sb.ToString();
        }


    }
}