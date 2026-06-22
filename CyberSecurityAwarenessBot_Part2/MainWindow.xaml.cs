using System.Windows;
using System.Windows.Input;
using System.Media;
using System.Collections.Generic;

namespace CyberSecurityAwarenessBot_Part2
{
    public partial class MainWindow : Window
    {
        private Chatbot chatbot;
        private SoundPlayer player;


    public delegate string ChatbotDelegate(string input);
        private ChatbotDelegate processMessage;

        private List<CyberTask> tasks = new List<CyberTask>();
        private TaskRepository taskRepository = new TaskRepository();
        // QUIZ
        private QuizManager quizManager;
        private bool quizRunning = false;

        public MainWindow()
        {
            InitializeComponent();

            try
            {
                player = new SoundPlayer("Greeting.wav");
                player.Play();
            }
            catch
            {
            }

            chatbot = new Chatbot();
            processMessage = chatbot.GetResponse;

            quizManager = new QuizManager();

            ActivityLog.Add("Application Started");

            ChatDisplay.AppendText("═══════════════════════════════\n");
            ChatDisplay.AppendText(" Cybersecurity Awareness Bot\n");
            ChatDisplay.AppendText("═══════════════════════════════\n\n");

            ChatDisplay.AppendText("Bot: Hello! I am your Cybersecurity Awareness Bot.\n");
            ChatDisplay.AppendText("Bot: Ask me about passwords, phishing, scams, malware, or privacy.\n\n");
        }

        // SEND BUTTON
        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        // ENTER KEY SUPPORT
        private void UserInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendMessage();
            }
        }

        private void SendMessage()
        {
            string msg = UserInput.Text;

            if (string.IsNullOrWhiteSpace(msg))
                return;

            ChatDisplay.AppendText("You: " + msg + "\n");

            string lowerInput = msg.ToLower();

            // =========================
            // QUIZ MODE
            // =========================
            if (quizRunning)
            {
                QuizQuestion currentQuestion =
                    quizManager.Questions[quizManager.CurrentQuestionIndex];

                if (lowerInput == currentQuestion.CorrectAnswer)
                {
                    quizManager.Score++;

                    ChatDisplay.AppendText(
                        "Bot: Correct! " +
                        currentQuestion.Explanation +
                        "\n\n");
                }
                else
                {
                    ChatDisplay.AppendText(
                        "Bot: Incorrect. " +
                        currentQuestion.Explanation +
                        "\n\n");
                }

                quizManager.CurrentQuestionIndex++;

                if (quizManager.CurrentQuestionIndex <
                    quizManager.Questions.Count)
                {
                    ChatDisplay.AppendText(
                        quizManager.Questions[
                            quizManager.CurrentQuestionIndex
                        ].Question +
                        "\n(Type True or False)\n\n");
                }
                else
                {
                    quizRunning = false;

                    ChatDisplay.AppendText(
                        "===== QUIZ COMPLETE =====\n");

                    ChatDisplay.AppendText(
                        "Final Score: " +
                        quizManager.Score +
                        "/" +
                        quizManager.Questions.Count +
                        "\n\n");

                    ActivityLog.Add(
                        "Quiz Completed - Score: " +
                        quizManager.Score +
                        "/" +
                        quizManager.Questions.Count);
                }

                UserInput.Clear();
                ChatDisplay.ScrollToEnd();
                return;
            }

            // =========================
            // NLP TASK DETECTION
            // =========================

            if (lowerInput.Contains("add task") ||
                lowerInput.Contains("create task") ||
                lowerInput.Contains("new task"))
            {
                AddTaskButton_Click(null, null);

                UserInput.Clear();
                return;
            }

            if (lowerInput.Contains("view tasks") ||
                lowerInput.Contains("show tasks"))
            {
                ViewTasksButton_Click(null, null);

                UserInput.Clear();
                return;
            }

            if (lowerInput.Contains("complete task") ||
                lowerInput.Contains("finish task"))
            {
                CompleteTaskButton_Click(null, null);

                UserInput.Clear();
                return;
            }

            if (lowerInput.Contains("activity log") ||
                lowerInput.Contains("what have you done for me"))
            {
                ActivityLogButton_Click(null, null);

                UserInput.Clear();
                return;
            }

            if (lowerInput.Contains("start quiz") ||
                lowerInput.Contains("play quiz"))
            {
                StartQuizButton_Click(null, null);

                UserInput.Clear();
                return;
            }

            // =========================
            // NORMAL CHATBOT
            // =========================

            string reply = processMessage(msg);

            ChatDisplay.AppendText("Bot: " + reply + "\n\n");

            ActivityLog.Add("User Message: " + msg);

            UserInput.Clear();

            ChatDisplay.ScrollToEnd();
        }

        // QUICK PASSWORD BUTTON
        private void QuickPassword_Click(object sender, RoutedEventArgs e)
        {
            UserInput.Text = "password";
            SendMessage();
        }

        // QUICK PHISHING BUTTON
        private void QuickPhishing_Click(object sender, RoutedEventArgs e)
        {
            UserInput.Text = "phishing";
            SendMessage();
        }

        // QUICK PRIVACY BUTTON
        private void QuickPrivacy_Click(object sender, RoutedEventArgs e)
        {
            UserInput.Text = "privacy";
            SendMessage();
        }

        // START QUIZ
        private void StartQuizButton_Click(object sender, RoutedEventArgs e)
        {
            quizManager = new QuizManager();

            quizRunning = true;

            ActivityLog.Add("Quiz Started");

            ChatDisplay.AppendText(
                "\n===== CYBERSECURITY QUIZ =====\n");

            ChatDisplay.AppendText(
                quizManager.Questions[0].Question +
                "\n(Type True or False)\n\n");

            ChatDisplay.ScrollToEnd();
        }

        // ADD TASK
        private void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            CyberTask task = new CyberTask
            {
                Title = "Enable 2FA",
                Description = "Improve account security",
                Reminder = "3 Days",
                IsCompleted = false
            };

            tasks.Add(task);
            taskRepository.AddTask(task);

            ActivityLog.Add("Task Added: " + task.Title);

            ChatDisplay.AppendText(
                "\nTask Added:\n" +
                "Title: " + task.Title + "\n" +
                "Description: " + task.Description + "\n" +
                "Reminder: " + task.Reminder + "\n\n");

            ChatDisplay.ScrollToEnd();
        }

        // VIEW TASKS
        private void ViewTasksButton_Click(object sender, RoutedEventArgs e)
        {
            ChatDisplay.AppendText("\n===== TASK LIST =====\n");

            if (tasks.Count == 0)
            {
                ChatDisplay.AppendText("No tasks available.\n");
            }
            else
            {
                int i = 1;

                foreach (var task in tasks)
                {
                    ChatDisplay.AppendText(
                        i + ". " + task.Title +
                        " | " +
                        (task.IsCompleted ? "Completed" : "Pending") +
                        "\n");

                    ChatDisplay.AppendText(
                        "Description: " + task.Description + "\n");

                    ChatDisplay.AppendText(
                        "Reminder: " + task.Reminder + "\n\n");

                    i++;
                }
            }

            ChatDisplay.AppendText("=====================\n\n");

            ActivityLog.Add("Viewed Task List");

            ChatDisplay.ScrollToEnd();
        }

        // COMPLETE TASK
        private void CompleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var task in tasks)
            {
                if (!task.IsCompleted)
                {
                    task.IsCompleted = true;

                    ActivityLog.Add("Task Completed: " + task.Title);

                    ChatDisplay.AppendText(
                        "\nTask Completed:\n" +
                        task.Title + "\n\n");

                    ChatDisplay.ScrollToEnd();
                    return;
                }
            }

            ChatDisplay.AppendText("\nAll tasks are already completed.\n\n");
            ChatDisplay.ScrollToEnd();
        }

        // ACTIVITY LOG
        private void ActivityLogButton_Click(object sender, RoutedEventArgs e)
        {
            ChatDisplay.AppendText("\n===== ACTIVITY LOG =====\n");

            var logs = ActivityLog.GetRecentActivities();

            if (logs.Count == 0)
            {
                ChatDisplay.AppendText("No activity yet.\n");
            }
            else
            {
                foreach (var log in logs)
                {
                    ChatDisplay.AppendText(log + "\n");
                }
            }

            ChatDisplay.AppendText("========================\n\n");

            ChatDisplay.ScrollToEnd();
        }
    }


}
