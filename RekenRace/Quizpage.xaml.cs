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
    public partial class Quizepage : Window
    {
        private string difficulty;

        public Quizepage(string selectedDifficulty)
        {
            InitializeComponent();
            difficulty = selectedDifficulty;
            MessageBox.Show("Difficulty set to: " + difficulty); // Just to confirm
        }
    }
}
