using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Media; 

namespace RekenRace
{
    public partial class Toetspagina : Window
    {
        private string playerName;
        private string difficulty;
        private int score = 0;
        private int questionCount = 0;
        private int correctAnswer;
        private Random random = new Random();

        public Toetspagina(string name, string selectedDifficulty)
        {
            InitializeComponent();
            playerName = name;
            difficulty = selectedDifficulty;
            GenerateQuestion();
        }

        private void GenerateQuestion()
        {
            if (questionCount >= 10)
            {
                Resultatenpagina resultPage = new Resultatenpagina(playerName, score);
                resultPage.Show();
                this.Close();
                return;
            }

            int num1, num2;
            string operation = "+";

            switch (difficulty)
            {
                case "Easy":
                    num1 = random.Next(1, 10);
                    num2 = random.Next(1, 10);
                    correctAnswer = num1 + num2;
                    break;
                case "Medium":
                    num1 = random.Next(10, 50);
                    num2 = random.Next(10, 50);
                    operation = random.Next(2) == 0 ? "+" : "-";
                    correctAnswer = operation == "+" ? num1 + num2 : num1 - num2;
                    break;
                case "Hard":
                    num1 = random.Next(10, 100);
                    num2 = random.Next(1, 10);
                    operation = random.Next(2) == 0 ? "*" : "/";
                    correctAnswer = operation == "*" ? num1 * num2 : num1 / num2;
                    break;
                default:
                    num1 = num2 = 0;
                    break;
            }

            questionCount++;
            QuestionLabel.Text = $"Question {questionCount}: {num1} {operation} {num2} = ?";
            AnswerBox.Text = "";
        }

        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(AnswerBox.Text, out int userAnswer))
            {
                if (userAnswer == correctAnswer)
                {
                    score++;
                    PlaySound("Views/Resources/Correct.wav");
                }
                else
                {
                    PlaySound("Views/Resources/Incorrect.wav"); 
                }
                ScoreLabel.Text = $"Score: {score}";
                GenerateQuestion();
            }
            else
            {
                MessageBox.Show("Please enter a valid number.");
            }
        }

        private void PlaySound(string soundFilePath)
        {
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string fullPath = System.IO.Path.Combine(basePath, soundFilePath);

                SoundPlayer player = new SoundPlayer(fullPath);
                player.Load();
                player.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error playing sound: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
