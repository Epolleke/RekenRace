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

namespace RekenRace
{
    public partial class Resultatenpagina : Window
    {
        private string playerName;
        private int finalScore;

        public Resultatenpagina(string name, int score)
        {
            InitializeComponent();
            playerName = name;
            finalScore = score;

            ResultLabel.Text = $"Jouw score: {finalScore}";
            CheckHighscore();
        }

        private void CheckHighscore()
        {
            Highscore currentHigh = HighscoreManager.LoadHighscore();

            if (currentHigh == null || finalScore > currentHigh.Score)
            {
                // New highscore!
                Highscore newHigh = new Highscore { PlayerName = playerName, Score = finalScore };
                HighscoreManager.SaveHighscore(newHigh);

                ResultLabel.Text += "\n🎉 Nieuwe highscore!";
            }
            else
            {
                ResultLabel.Text += $"\nHuidige highscore: {currentHigh.PlayerName} - {currentHigh.Score}";
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

    }
}
