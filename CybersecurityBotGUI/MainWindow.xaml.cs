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
    /// 



    public partial class MainWindow : Window
    {
        private enum CommandType
        {
            None,
            AddTask,
            ShowTasks,
            CompleteTask,
            DeleteTask,
            StartQuiz,
            ShowActivityLog,
            ShowHistory
        }

        private (CommandType command, string argument) ParseUserIntent(string input)
        {
            string lower = input.ToLower().Trim();

            // TASK COMMANDS
            if (lower.Contains("add") && lower.Contains("task"))
                return (CommandType.AddTask, input.Substring(input.IndexOf("task") + 4).Trim());

            if (lower.Contains("show") && lower.Contains("task") || lower.Contains("list") && lower.Contains("task") || lower.Contains("view") && lower.Contains("task"))
                return (CommandType.ShowTasks, null);

            if (lower.Contains("complete") && lower.Contains("task") || lower.Contains("finish") && lower.Contains("task") || lower.Contains("mark") && lower.Contains("task"))
            {
                string arg = input;
                foreach (var kw in new[] { "complete task", "finish task", "mark task", "mark as done" })
                {
                    if (lower.Contains(kw))
                    {
                        arg = input.Substring(input.ToLower().IndexOf(kw) + kw.Length).Trim();
                        break;
                    }
                }
                return (CommandType.CompleteTask, arg);
            }

            if (lower.Contains("delete") && lower.Contains("task") || lower.Contains("remove") && lower.Contains("task"))
            {
                string arg = input;
                foreach (var kw in new[] { "delete task", "remove task" })
                {
                    if (lower.Contains(kw))
                    {
                        arg = input.Substring(input.ToLower().IndexOf(kw) + kw.Length).Trim();
                        break;
                    }
                }
                return (CommandType.DeleteTask, arg);
            }

            // QUIZ COMMANDS
            if (lower.Contains("start") && lower.Contains("quiz") || lower.Contains("take") && lower.Contains("quiz") || lower.Contains("begin") && lower.Contains("quiz"))
                return (CommandType.StartQuiz, null);

            // ACTIVITY LOG
            if (lower.Contains("activity") && lower.Contains("log") || lower.Contains("what have you done") || lower.Contains("view log"))
                return (CommandType.ShowActivityLog, null);

            // HISTORY (conversation)
            if (lower.Contains("show history") || lower.Contains("conversation") || lower.Contains("what did we talk about"))
                return (CommandType.ShowHistory, null);

            return (CommandType.None, null);
        }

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

            var (command, argument) = ParseUserIntent(userMessage);

            string response = null;

            switch (command)
            {
                case CommandType.AddTask:
                    if (string.IsNullOrWhiteSpace(argument))
                        response = "Please specify a task title. Example: 'add task Enable 2FA'";
                    else
                    {
                        var task = new TaskItem { Title = argument, Description = "", ReminderDate = null };
                        dbHelper.AddTask(task);
                        LogActivity($"Task added: '{argument}'");
                        response = $"✅ Task '{argument}' added successfully!";
                    }
                    break;

                case CommandType.ShowTasks:
                    var tasks = dbHelper.GetAllTasks();
                    if (tasks.Count == 0)
                        response = "📋 You have no tasks yet. Use 'add task <title>' to create one.";
                    else
                    {
                        string result = "📋 **Your Tasks:**\n";
                        foreach (var t in tasks)
                        {
                            string status = t.IsCompleted ? "✅" : "⏳";
                            string reminder = t.ReminderDate.HasValue ? $" (reminder: {t.ReminderDate.Value.ToShortDateString()})" : "";
                            result += $"{status} {t.Title}{reminder}\n";
                            if (!string.IsNullOrEmpty(t.Description))
                                result += $"   └ {t.Description}\n";
                        }
                        response = result;
                    }
                    break;

                case CommandType.CompleteTask:
                    if (string.IsNullOrWhiteSpace(argument))
                        response = "Please specify a task title or ID to complete. Example: 'complete task Enable 2FA'";
                    else
                    {
                        var allTasks = dbHelper.GetAllTasks();
                        TaskItem taskToComplete = null;
                        // try by ID
                        if (int.TryParse(argument, out int id))
                            taskToComplete = allTasks.Find(t => t.Id == id && !t.IsCompleted);
                        else
                            taskToComplete = allTasks.Find(t => t.Title.Equals(argument, StringComparison.OrdinalIgnoreCase) && !t.IsCompleted);

                        if (taskToComplete != null)
                        {
                            dbHelper.MarkTaskAsCompleted(taskToComplete.Id);
                            LogActivity($"Task completed: '{taskToComplete.Title}'");
                            response = $"✅ Task '{taskToComplete.Title}' marked as completed!";
                        }
                        else
                        {
                            var alreadyCompleted = allTasks.Find(t => t.Title.Equals(argument, StringComparison.OrdinalIgnoreCase) && t.IsCompleted);
                            if (alreadyCompleted != null)
                                response = $"ℹ️ Task '{argument}' is already completed.";
                            else
                                response = $"❌ No pending task found with title or ID '{argument}'.";
                        }
                    }
                    break;

                case CommandType.DeleteTask:
                    if (string.IsNullOrWhiteSpace(argument))
                        response = "Please specify a task title or ID to delete. Example: 'delete task Enable 2FA'";
                    else
                    {
                        var allTasks = dbHelper.GetAllTasks();
                        TaskItem taskToDelete = null;
                        if (int.TryParse(argument, out int id))
                            taskToDelete = allTasks.Find(t => t.Id == id);
                        else
                            taskToDelete = allTasks.Find(t => t.Title.Equals(argument, StringComparison.OrdinalIgnoreCase));

                        if (taskToDelete != null)
                        {
                            dbHelper.DeleteTask(taskToDelete.Id);
                            LogActivity($"Task deleted: '{taskToDelete.Title}'");
                            response = $"🗑️ Task '{taskToDelete.Title}' deleted.";
                        }
                        else
                            response = $"❌ No task found with title or ID '{argument}'.";
                    }
                    break;

                case CommandType.StartQuiz:
                    quizHelper.StartQuiz();
                    LogActivity("Quiz started");
                    QuizStartButton.Visibility = Visibility.Collapsed;
                    QuizNextButton.Visibility = Visibility.Collapsed;
                    QuizRestartButton.Visibility = Visibility.Collapsed;
                    DisplayCurrentQuestion();
                    response = "🎯 Quiz started! Go to the Quiz tab to answer questions.";
                    break;

                case CommandType.ShowActivityLog:
                    response = GetActivityLogString();
                    break;

                case CommandType.ShowHistory:
                    response = BuildHistoryString();
                    break;

                default:
                    response = responder.GetResponse(userMessage);
                    break;
            }

            // Add bot response to chat
            chatMessages.Add(new ChatMessage { Text = response, IsUser = false });
            AddConversationEntry(userMessage, response);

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