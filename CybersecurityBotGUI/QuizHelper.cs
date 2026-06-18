using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CybersecurityBotGUI
{
    public class QuizHelper
    {
        private List<QuizQuestion> questions;
        private int currentQuestionIndex = 0;
        private int score = 0;
        private bool quizActive = false;

        public QuizHelper()
        {
            LoadQuestions();
        }

        private void LoadQuestions()
        {
            questions = new List<QuizQuestion>
            {
                // 1. Password safety
                new QuizQuestion
                {
                    QuestionText = "What is the best practice for creating a strong password?",
                    Options = new List<string> {
                        "A) Use your birthday",
                        "B) Use a mix of uppercase, lowercase, numbers, and symbols",
                        "C) Use the same password for all accounts",
                        "D) Use a single word from the dictionary"
                    },
                    CorrectAnswerIndex = 1,
                    Explanation = "A strong password uses a combination of character types and is unique. Avoid personal info or common words."
                },
                // 2. Phishing
                new QuizQuestion
                {
                    QuestionText = "You receive an email from your bank asking you to click a link to verify your account. What should you do?",
                    Options = new List<string> {
                        "A) Click the link immediately",
                        "B) Reply with your account details",
                        "C) Hover over the link to check the URL, then contact your bank directly using a known number",
                        "D) Forward the email to your friends"
                    },
                    CorrectAnswerIndex = 2,
                    Explanation = "Never click links in unsolicited emails. Always verify the sender and contact the organization directly using official channels."
                },
                // 3. Safe browsing
                new QuizQuestion
                {
                    QuestionText = "What does the padlock icon in the address bar indicate?",
                    Options = new List<string> {
                        "A) The website is safe and trustworthy",
                        "B) The connection is encrypted (HTTPS)",
                        "C) The website has no viruses",
                        "D) You are logged in"
                    },
                    CorrectAnswerIndex = 1,
                    Explanation = "The padlock indicates an HTTPS connection, meaning data between your browser and the site is encrypted."
                },
                // 4. 2FA
                new QuizQuestion
                {
                    QuestionText = "What is two-factor authentication (2FA)?",
                    Options = new List<string> {
                        "A) Using two different passwords",
                        "B) A security method that requires two separate forms of identification",
                        "C) A way to reset your password",
                        "D) A type of antivirus software"
                    },
                    CorrectAnswerIndex = 1,
                    Explanation = "2FA adds a second layer of security, usually a code from an app or SMS, in addition to your password."
                },
                // 5. Updates
                new QuizQuestion
                {
                    QuestionText = "Why is it important to install software updates promptly?",
                    Options = new List<string> {
                        "A) They add new features only",
                        "B) They fix security vulnerabilities",
                        "C) They make your computer faster",
                        "D) They are optional and not important"
                    },
                    CorrectAnswerIndex = 1,
                    Explanation = "Updates often contain critical security patches that protect against known threats."
                },
                // 6. Malware
                new QuizQuestion
                {
                    QuestionText = "What is a common way to get malware on your device?",
                    Options = new List<string> {
                        "A) Opening an email attachment from an unknown sender",
                        "B) Using a password manager",
                        "C) Enabling 2FA",
                        "D) Updating your software"
                    },
                    CorrectAnswerIndex = 0,
                    Explanation = "Email attachments from unknown senders are a frequent source of malware. Never open suspicious attachments."
                },
                // 7. Social media privacy
                new QuizQuestion
                {
                    QuestionText = "What is a good practice for social media privacy?",
                    Options = new List<string> {
                        "A) Share your location publicly",
                        "B) Accept friend requests from everyone",
                        "C) Post your phone number and address",
                        "D) Review your privacy settings and limit who can see your posts"
                    },
                    CorrectAnswerIndex = 3,
                    Explanation = "Adjusting privacy settings helps control who sees your information and reduces exposure to scams."
                },
                // 8. Backups
                new QuizQuestion
                {
                    QuestionText = "What is the 3-2-1 backup rule?",
                    Options = new List<string> {
                        "A) 3 copies, 2 different media, 1 offsite",
                        "B) 3 backups, 2 days, 1 hour",
                        "C) 3 passwords, 2 accounts, 1 device",
                        "D) 3 antivirus, 2 firewalls, 1 VPN"
                    },
                    CorrectAnswerIndex = 0,
                    Explanation = "The 3-2-1 rule means: keep 3 copies of your data, on 2 different media, with 1 copy stored offsite."
                },
                // 9. Wi-Fi security
                new QuizQuestion
                {
                    QuestionText = "What should you do to secure your home Wi-Fi?",
                    Options = new List<string> {
                        "A) Leave the default router password",
                        "B) Disable encryption for faster speed",
                        "C) Change the default admin password and use WPA2 or WPA3 encryption",
                        "D) Keep the Wi-Fi name (SSID) as the default"
                    },
                    CorrectAnswerIndex = 2,
                    Explanation = "Changing the default password and using strong encryption prevents unauthorized access to your network."
                },
                // 10. Identity theft
                new QuizQuestion
                {
                    QuestionText = "How can you reduce the risk of identity theft?",
                    Options = new List<string> {
                        "A) Share your ID number on social media",
                        "B) Monitor your bank statements regularly",
                        "C) Use the same password for everything",
                        "D) Throw away documents with personal info in the trash"
                    },
                    CorrectAnswerIndex = 1,
                    Explanation = "Monitoring financial statements helps you detect unauthorized transactions early."
                },
                // 11. True/False example (bonus – we handle this in the GUI logic)
                new QuizQuestion
                {
                    QuestionText = "True or False: Using public Wi-Fi to access online banking without a VPN is safe.",
                    Options = new List<string> { "A) True", "B) False" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Public Wi-Fi is often unencrypted. Hackers can intercept your data. Always use a VPN for sensitive activities."
                },
                // 12. Phishing (extra)
                new QuizQuestion
                {
                    QuestionText = "What is a common sign of a phishing email?",
                    Options = new List<string> {
                        "A) The email addresses you by your full name",
                        "B) The email has spelling and grammar mistakes",
                        "C) The email is from a trusted contact",
                        "D) The email has a secure link (HTTPS)"
                    },
                    CorrectAnswerIndex = 1,
                    Explanation = "Phishing emails often contain poor grammar, spelling errors, and urgent requests to click links."
                }
            };
        }

        public QuizQuestion GetCurrentQuestion()
        {
            if (!quizActive || currentQuestionIndex >= questions.Count)
                return null;
            return questions[currentQuestionIndex];
        }

        public bool SubmitAnswer(int selectedOptionIndex)
        {
            if (!quizActive || currentQuestionIndex >= questions.Count)
                return false;

            var current = questions[currentQuestionIndex];
            bool isCorrect = (selectedOptionIndex == current.CorrectAnswerIndex);
            if (isCorrect)
                score++;

            currentQuestionIndex++;
            if (currentQuestionIndex >= questions.Count)
                quizActive = false;

            return isCorrect;
        }

        public void StartQuiz()
        {
            currentQuestionIndex = 0;
            score = 0;
            quizActive = true;
        }

        public bool IsQuizActive()
        {
            return quizActive;
        }

        public int GetTotalQuestions()
        {
            return questions.Count;
        }

        public int GetCurrentQuestionNumber()
        {
            return currentQuestionIndex + 1;
        }

        public int GetScore()
        {
            return score;
        }

        public bool IsQuizFinished()
        {
            return !quizActive && currentQuestionIndex >= questions.Count;
        }

        public int GetCorrectAnswerIndex()
        {
            if (!quizActive && currentQuestionIndex > 0)
            {
                return questions[currentQuestionIndex - 1].CorrectAnswerIndex;
            }
            return -1;
        }

        public string GetExplanationForCurrentQuestion()
        {
            if (currentQuestionIndex > 0 && currentQuestionIndex <= questions.Count)
            {
                return questions[currentQuestionIndex - 1].Explanation;
            }
            return "";
        }
    }
}
