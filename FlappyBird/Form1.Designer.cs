namespace FlappyBird
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            pbBird = new PictureBox();
            pbPipeTop2 = new PictureBox();
            pbPipeBottom2 = new PictureBox();
            pbPipeBottom1 = new PictureBox();
            pbPipeTop1 = new PictureBox();
            pbGround = new PictureBox();
            lblScore = new Label();
            lblGameOver = new Label();
            btnRestart = new Button();
            gameTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pbBird).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPipeTop2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPipeBottom2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPipeBottom1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPipeTop1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbGround).BeginInit();
            SuspendLayout();
            // 
            // pbBird
            // 
            pbBird.BackColor = Color.Yellow;
            pbBird.Location = new Point(100, 250);
            pbBird.Name = "pbBird";
            pbBird.Size = new Size(40, 30);
            pbBird.TabIndex = 2;
            pbBird.TabStop = false;
            // 
            // pbPipeTop2
            // 
            pbPipeTop2.BackColor = Color.Green;
            pbPipeTop2.Location = new Point(750, 0);
            pbPipeTop2.Name = "pbPipeTop2";
            pbPipeTop2.Size = new Size(70, 200);
            pbPipeTop2.TabIndex = 3;
            pbPipeTop2.TabStop = false;
            // 
            // pbPipeBottom2
            // 
            pbPipeBottom2.BackColor = Color.Green;
            pbPipeBottom2.Location = new Point(750, 350);
            pbPipeBottom2.Name = "pbPipeBottom2";
            pbPipeBottom2.Size = new Size(70, 200);
            pbPipeBottom2.TabIndex = 4;
            pbPipeBottom2.TabStop = false;
            // 
            // pbPipeBottom1
            // 
            pbPipeBottom1.BackColor = Color.Green;
            pbPipeBottom1.Location = new Point(356, 351);
            pbPipeBottom1.Name = "pbPipeBottom1";
            pbPipeBottom1.Size = new Size(70, 200);
            pbPipeBottom1.TabIndex = 6;
            pbPipeBottom1.TabStop = false;
            // 
            // pbPipeTop1
            // 
            pbPipeTop1.BackColor = Color.Green;
            pbPipeTop1.Location = new Point(356, 1);
            pbPipeTop1.Name = "pbPipeTop1";
            pbPipeTop1.Size = new Size(70, 200);
            pbPipeTop1.TabIndex = 5;
            pbPipeTop1.TabStop = false;
            // 
            // pbGround
            // 
            pbGround.BackColor = Color.SaddleBrown;
            pbGround.Location = new Point(0, 500);
            pbGround.Name = "pbGround";
            pbGround.Size = new Size(800, 60);
            pbGround.TabIndex = 7;
            pbGround.TabStop = false;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.BackColor = Color.Transparent;
            lblScore.Font = new Font("Arial", 16F, FontStyle.Bold);
            lblScore.Location = new Point(10, 10);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(108, 32);
            lblScore.TabIndex = 8;
            lblScore.Text = "Skor: 0";
            // 
            // lblGameOver
            // 
            lblGameOver.AutoSize = true;
            lblGameOver.BackColor = Color.Transparent;
            lblGameOver.Font = new Font("Microsoft Sans Serif", 32F, FontStyle.Bold);
            lblGameOver.ForeColor = Color.Red;
            lblGameOver.Location = new Point(250, 200);
            lblGameOver.Name = "lblGameOver";
            lblGameOver.Size = new Size(362, 63);
            lblGameOver.TabIndex = 9;
            lblGameOver.Text = "GAME OVER";
            lblGameOver.Visible = false;
            // 
            // btnRestart
            // 
            btnRestart.Location = new Point(310, 290);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(180, 40);
            btnRestart.TabIndex = 10;
            btnRestart.TabStop = false;
            btnRestart.Text = "Yeniden Başlat (R)";
            btnRestart.UseVisualStyleBackColor = true;
            btnRestart.Visible = false;
            // 
            // gameTimer
            // 
            gameTimer.Interval = 20;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SkyBlue;
            ClientSize = new Size(782, 553);
            Controls.Add(btnRestart);
            Controls.Add(lblGameOver);
            Controls.Add(lblScore);
            Controls.Add(pbGround);
            Controls.Add(pbPipeBottom1);
            Controls.Add(pbPipeTop1);
            Controls.Add(pbPipeBottom2);
            Controls.Add(pbPipeTop2);
            Controls.Add(pbBird);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Flappy Bird";
            ((System.ComponentModel.ISupportInitialize)pbBird).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPipeTop2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPipeBottom2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPipeBottom1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPipeTop1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbGround).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbBird;
        private PictureBox pbPipeTop2;
        private PictureBox pbPipeBottom2;
        private PictureBox pbPipeBottom1;
        private PictureBox pbPipeTop1;
        private PictureBox pbGround;
        private Label lblScore;
        private Label lblGameOver;
        private Button btnRestart;
        private System.Windows.Forms.Timer gameTimer;
    }
}
