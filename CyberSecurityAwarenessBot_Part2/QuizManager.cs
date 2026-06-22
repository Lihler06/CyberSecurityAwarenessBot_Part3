using System.Collections.Generic;

namespace CyberSecurityAwarenessBot_Part2
{
    public class QuizManager
    {
        public List<QuizQuestion> Questions { get; set; }

            public int CurrentQuestionIndex { get; set; }

        public int Score { get; set; }

        public QuizManager()
        {
            Questions = new List<QuizQuestion>()
            {
                new QuizQuestion
                {
               Question = "True or False: You should use the same password for all accounts.",
                     CorrectAnswer = "false",
                  Explanation = "Different passwords reduce risk if one account is compromised."
                },

                new QuizQuestion
                {
                    Question = "True or False: Phishing emails often pretend to be trusted organisations.",
                          CorrectAnswer = "true",
                    Explanation = "Scammers often impersonate trusted companies."
                },

                new QuizQuestion
                {
                      Question = "True or False: Two-factor authentication improves security.",
                    CorrectAnswer = "true",
                Explanation = "2FA adds an extra layer of protection."
                },

                new QuizQuestion
                {
                    Question = "True or False: You should share banking PINs online.",
                    CorrectAnswer = "false",
                 Explanation = "Never share banking credentials."
                },

                new QuizQuestion
                {
                    Question = "True or False: Strong passwords should contain numbers and symbols.",
                       CorrectAnswer = "true",
                    Explanation = "Complex passwords are harder to crack."
                },

                new QuizQuestion
                {
                 Question = "True or False: Public Wi-Fi is always safe.",
                    CorrectAnswer = "false",
                    Explanation = "Public Wi-Fi can expose your data."
                },

                new QuizQuestion
                {
                    Question = "True or False: Privacy settings should be reviewed regularly.",
                 CorrectAnswer = "true",
                    Explanation = "Reviewing settings helps protect personal data."
                },

                new QuizQuestion
                {
                    Question = "True or False: Antivirus software is unnecessary.",
                      CorrectAnswer = "false",
                    Explanation = "Antivirus software helps detect threats."
                },

                new QuizQuestion
                {
                    Question = "True or False: Clicking unknown links can be dangerous.",
                CorrectAnswer = "true",
                       Explanation = "Unknown links may contain malware or phishing attempts."
                },

                    new QuizQuestion
                {
                       Question = "True or False: Cybersecurity awareness is important.",
                  CorrectAnswer = "true",
                      Explanation = "Awareness helps users avoid cyber threats."
                }
            };

            CurrentQuestionIndex = 0;
            Score = 0;
        }
    }
}