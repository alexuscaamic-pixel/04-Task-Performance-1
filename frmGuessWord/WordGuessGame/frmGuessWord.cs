using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WordGuessGame
{
    public partial class frmGuessWord : Form
    {
        private string wordToGuess = "COMPUTER"; // The word to be guessed
        private StringBuilder displayedWord; // The word displayed with question marks
        private StringBuilder wrongGuessess; // The wrong letters guessed

        public frmGuessWord()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            Random rand = new Random();
            int randomIndex = rand.Next(1, wordToGuess.Length - 1); 

            displayedWord = new StringBuilder(wordToGuess.Length);

            for (int i = 0; i < wordToGuess.Length; i++)
            {
                if (i == 0 || i == wordToGuess.Length - 1 || i == randomIndex)
                    displayedWord.Append(wordToGuess[i]);
                else
                    displayedWord.Append('?');
            }

            lblWord.Text = displayedWord.ToString();
            wrongGuessess = new StringBuilder();
            lstWrong.Items.Clear();
            txtGuess.Text = "";
        }


        private void lblWord_Click(object sender, EventArgs e)
        {

        }

        private void btnGuess_Click(object sender, EventArgs e)
        {
            string input = txtGuess.Text.ToUpper().Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Please enter a letter or word.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            if (input.Length > 1)
            {
                
                if (!Regex.IsMatch(input, @"^[A-Z]+$"))
                {
                    MessageBox.Show("Please enter letters only (A-Z).", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGuess.Clear();
                    return;
                }

                if (input == wordToGuess)
                {
                    lblWord.Text = wordToGuess;
                    MessageBox.Show($"Congratulations! You've guessed the word: {wordToGuess}", "You Win!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    InitializeGame();
                }
                else
                {
                    if (!lstWrong.Items.Contains(input))
                    {
                        MessageBox.Show($"Wrong guess: {input}", "Incorrect Word", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        lstWrong.Items.Add(input); 
                    }
                    else
                    {
                        MessageBox.Show($"You already guessed the word '{input}'. Try a different one.", "Duplicate Guess", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            else 
            {
                char guessChar = input[0];

                if (!char.IsLetter(guessChar))
                {
                    MessageBox.Show("Please enter a valid letter (A-Z).", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGuess.Clear();
                    return;
                }

                if (displayedWord.ToString().Contains(guessChar) || wrongGuessess.ToString().Contains(guessChar))
                {
                    MessageBox.Show($"You have already guessed '{guessChar}'. Try a different one.", "Duplicate Guess", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtGuess.Clear();
                    return;
                }

                bool correctGuess = false;
                for (int i = 0; i < wordToGuess.Length; i++)
                {
                    if (wordToGuess[i] == guessChar)
                    {
                        displayedWord[i] = guessChar;
                        correctGuess = true;
                    }
                }

                if (correctGuess)
                {
                    lblWord.Text = displayedWord.ToString();
                    if (!displayedWord.ToString().Contains('?'))
                    {
                        MessageBox.Show($"Congratulations! You've guessed the word: {wordToGuess}", "You Win!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        InitializeGame();
                    }
                }
                else
                {
                    wrongGuessess.Append(guessChar);
                    lstWrong.Items.Add(guessChar);
                }
            }

            txtGuess.Clear();
            txtGuess.Focus();
        }

        private void txtGuess_TextChanged(object sender, EventArgs e)
        {
            txtGuess.Text = txtGuess.Text.ToUpper();
            txtGuess.SelectionStart = txtGuess.Text.Length; 
        }

        private void lstWrong_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblWrong_Click(object sender, EventArgs e)
        {

        }
    }
}
