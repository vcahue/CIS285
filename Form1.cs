using System;
using System.Windows.Forms;

namespace ScoreCalculator
{
    public partial class Form1 : Form
    {
        // Class-level variables
        private int scoreTotal = 0;
        private int scoreCount = 0;

        public Form1()
        {
            InitializeComponent();

            // Set Enter and Esc key behavior
            this.AcceptButton = btnAdd;
            this.CancelButton = btnExit;
        }

        // Add button logic
        private void btnAdd_Click(object sender, EventArgs e)
        {
            int score = int.Parse(txtScore.Text); // assuming valid input
            scoreTotal += score;
            scoreCount++;

            int average = scoreTotal / scoreCount;

            txtTotal.Text = scoreTotal.ToString();
            txtCount.Text = scoreCount.ToString();
            txtAverage.Text = average.ToString();

            txtScore.Clear();
            txtScore.Focus();
        }

        // Clear button logic
        private void btnClear_Click(object sender, EventArgs e)
        {
            scoreTotal = 0;
            scoreCount = 0;

            txtScore.Clear();
            txtTotal.Clear();
            txtCount.Clear();
            txtAverage.Clear();

            txtScore.Focus();
        }

        // Exit button logic
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

