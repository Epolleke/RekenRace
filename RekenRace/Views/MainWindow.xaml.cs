using System;
using System.Windows;
using System.Windows.Controls;

namespace RekenRace
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ShowHighscore();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            // Get the player's name
            string playerName = NameBox.Text.Trim();
            if (string.IsNullOrEmpty(playerName) || playerName == "Enter your name" || playerName == "Vul je naam in")
            {
                MessageBox.Show("Vul alsjeblieft je naam in.");
                return;
            }

            // Ensure a difficulty is selected
            if (Difficultybox.SelectedItem == null)
            {
                MessageBox.Show("Selecteer eerst een moeilijkheidsgraad.");
                return;
            }

            // Get difficulty via Tag (internal value like "Easy", "Medium", "Hard")
            ComboBoxItem selectedItem = Difficultybox.SelectedItem as ComboBoxItem;
            string selectedDifficulty = selectedItem?.Tag?.ToString();

            if (string.IsNullOrEmpty(selectedDifficulty))
            {
                MessageBox.Show("Ongeldige moeilijkheidsgraad.");
                return;
            }

            // Open quiz page and pass data
            Toetspagina toetsPage = new Toetspagina(playerName, selectedDifficulty);
            toetsPage.Show();
            this.Close();
        }

        private void ShowHighscore()
        {
            Highscore highscore = HighscoreManager.LoadHighscore();
            if (highscore != null)
            {
                HighscoreText.Text = $"🏆 Hoogste score: {highscore.PlayerName} - {highscore.Score}";
            }
            else
            {
                HighscoreText.Text = "🏆 Nog geen highscore!";
            }
        }
    }
}
