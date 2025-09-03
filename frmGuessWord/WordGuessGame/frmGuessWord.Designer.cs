namespace WordGuessGame
{
    partial class frmGuessWord
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblWord = new Label();
            txtGuess = new TextBox();
            btnGuess = new Button();
            lstWrong = new ListBox();
            lblWrong = new Label();
            SuspendLayout();
            // 
            // lblWord
            // 
            lblWord.BackColor = Color.DarkSeaGreen;
            lblWord.BorderStyle = BorderStyle.FixedSingle;
            lblWord.FlatStyle = FlatStyle.Flat;
            lblWord.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWord.ForeColor = Color.White;
            lblWord.Location = new Point(187, 67);
            lblWord.Name = "lblWord";
            lblWord.Size = new Size(400, 59);
            lblWord.TabIndex = 0;
            lblWord.Text = "Guess The Word";
            lblWord.TextAlign = ContentAlignment.MiddleCenter;
            lblWord.Click += lblWord_Click;
            // 
            // txtGuess
            // 
            txtGuess.BackColor = Color.White;
            txtGuess.BorderStyle = BorderStyle.FixedSingle;
            txtGuess.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtGuess.Location = new Point(242, 129);
            txtGuess.Name = "txtGuess";
            txtGuess.Size = new Size(278, 32);
            txtGuess.TabIndex = 1;
            txtGuess.TextAlign = HorizontalAlignment.Center;
            txtGuess.TextChanged += txtGuess_TextChanged;
            // 
            // btnGuess
            // 
            btnGuess.BackColor = Color.DarkSeaGreen;
            btnGuess.FlatStyle = FlatStyle.Flat;
            btnGuess.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuess.ForeColor = Color.White;
            btnGuess.Location = new Point(303, 167);
            btnGuess.Name = "btnGuess";
            btnGuess.Size = new Size(160, 37);
            btnGuess.TabIndex = 2;
            btnGuess.Text = "Guess!";
            btnGuess.UseVisualStyleBackColor = false;
            btnGuess.Click += btnGuess_Click;
            // 
            // lstWrong
            // 
            lstWrong.BorderStyle = BorderStyle.FixedSingle;
            lstWrong.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstWrong.FormattingEnabled = true;
            lstWrong.ItemHeight = 23;
            lstWrong.Location = new Point(593, 106);
            lstWrong.Name = "lstWrong";
            lstWrong.Size = new Size(240, 186);
            lstWrong.TabIndex = 3;
            lstWrong.SelectedIndexChanged += lstWrong_SelectedIndexChanged;
            // 
            // lblWrong
            // 
            lblWrong.BackColor = Color.DarkSeaGreen;
            lblWrong.BorderStyle = BorderStyle.FixedSingle;
            lblWrong.FlatStyle = FlatStyle.Flat;
            lblWrong.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWrong.ForeColor = Color.White;
            lblWrong.Location = new Point(593, 67);
            lblWrong.Name = "lblWrong";
            lblWrong.Size = new Size(240, 36);
            lblWrong.TabIndex = 4;
            lblWrong.Text = "Wrong Guess";
            lblWrong.TextAlign = ContentAlignment.MiddleCenter;
            lblWrong.Click += lblWrong_Click;
            // 
            // frmGuessWord
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1109, 497);
            Controls.Add(lblWrong);
            Controls.Add(lstWrong);
            Controls.Add(btnGuess);
            Controls.Add(txtGuess);
            Controls.Add(lblWord);
            Name = "frmGuessWord";
            Text = "Caamic's Guessing Game";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWord;
        private TextBox txtGuess;
        private Button btnGuess;
        private ListBox lstWrong;
        private Label lblWrong;
    }
}
