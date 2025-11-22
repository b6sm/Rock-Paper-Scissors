namespace Rock_Paper_Scissors_Project
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.btnRestGame = new System.Windows.Forms.Button();
            this.lbComputerWinColor = new System.Windows.Forms.Label();
            this.lbPlayerWinColor = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbPlayerWinTimes = new System.Windows.Forms.Label();
            this.lbComputerWinTimes = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbDrawTimes = new System.Windows.Forms.Label();
            this.lbFinalWinner = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.pbComputerImag = new System.Windows.Forms.PictureBox();
            this.pbPlayerImag = new System.Windows.Forms.PictureBox();
            this.btnScissors = new System.Windows.Forms.Button();
            this.btnPaper = new System.Windows.Forms.Button();
            this.btnRock = new System.Windows.Forms.Button();
            this.btnNextRound = new System.Windows.Forms.Button();
            this.lbNumberOfTimesPlayed = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lbNumberOfRounds = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbComputerImag)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPlayerImag)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(25, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 19);
            this.label1.TabIndex = 5;
            this.label1.Text = "Player Win Times  ";
            // 
            // btnRestGame
            // 
            this.btnRestGame.BackColor = System.Drawing.Color.White;
            this.btnRestGame.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnRestGame.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnRestGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestGame.Location = new System.Drawing.Point(702, 262);
            this.btnRestGame.Name = "btnRestGame";
            this.btnRestGame.Size = new System.Drawing.Size(76, 49);
            this.btnRestGame.TabIndex = 6;
            this.btnRestGame.Text = "Rest Game";
            this.btnRestGame.UseVisualStyleBackColor = false;
            this.btnRestGame.Click += new System.EventHandler(this.btnRestGame_Click);
            // 
            // lbComputerWinColor
            // 
            this.lbComputerWinColor.AutoSize = true;
            this.lbComputerWinColor.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbComputerWinColor.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lbComputerWinColor.Location = new System.Drawing.Point(420, 15);
            this.lbComputerWinColor.Name = "lbComputerWinColor";
            this.lbComputerWinColor.Size = new System.Drawing.Size(117, 16);
            this.lbComputerWinColor.TabIndex = 7;
            this.lbComputerWinColor.Text = "Computer Choice";
            // 
            // lbPlayerWinColor
            // 
            this.lbPlayerWinColor.AutoSize = true;
            this.lbPlayerWinColor.BackColor = System.Drawing.SystemColors.WindowText;
            this.lbPlayerWinColor.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlayerWinColor.ForeColor = System.Drawing.SystemColors.Window;
            this.lbPlayerWinColor.Location = new System.Drawing.Point(272, 15);
            this.lbPlayerWinColor.Name = "lbPlayerWinColor";
            this.lbPlayerWinColor.Size = new System.Drawing.Size(95, 16);
            this.lbPlayerWinColor.TabIndex = 8;
            this.lbPlayerWinColor.Text = "Player Choice";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(584, 71);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(194, 19);
            this.label4.TabIndex = 9;
            this.label4.Text = "Computer Win Times   ";
            // 
            // lbPlayerWinTimes
            // 
            this.lbPlayerWinTimes.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlayerWinTimes.ForeColor = System.Drawing.Color.Aqua;
            this.lbPlayerWinTimes.Location = new System.Drawing.Point(79, 102);
            this.lbPlayerWinTimes.Name = "lbPlayerWinTimes";
            this.lbPlayerWinTimes.Size = new System.Drawing.Size(64, 19);
            this.lbPlayerWinTimes.TabIndex = 10;
            this.lbPlayerWinTimes.Text = "0 ";
            this.lbPlayerWinTimes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbComputerWinTimes
            // 
            this.lbComputerWinTimes.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbComputerWinTimes.ForeColor = System.Drawing.Color.Aqua;
            this.lbComputerWinTimes.Location = new System.Drawing.Point(642, 102);
            this.lbComputerWinTimes.Name = "lbComputerWinTimes";
            this.lbComputerWinTimes.Size = new System.Drawing.Size(72, 19);
            this.lbComputerWinTimes.TabIndex = 11;
            this.lbComputerWinTimes.Text = "0 ";
            this.lbComputerWinTimes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label7.Location = new System.Drawing.Point(53, 140);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(116, 19);
            this.label7.TabIndex = 12;
            this.label7.Text = "Draw Times  ";
            // 
            // lbDrawTimes
            // 
            this.lbDrawTimes.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDrawTimes.ForeColor = System.Drawing.Color.Aqua;
            this.lbDrawTimes.Location = new System.Drawing.Point(79, 175);
            this.lbDrawTimes.Name = "lbDrawTimes";
            this.lbDrawTimes.Size = new System.Drawing.Size(64, 19);
            this.lbDrawTimes.TabIndex = 13;
            this.lbDrawTimes.Text = "0 ";
            this.lbDrawTimes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbFinalWinner
            // 
            this.lbFinalWinner.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFinalWinner.ForeColor = System.Drawing.Color.Aqua;
            this.lbFinalWinner.Location = new System.Drawing.Point(52, 292);
            this.lbFinalWinner.Name = "lbFinalWinner";
            this.lbFinalWinner.Size = new System.Drawing.Size(117, 19);
            this.lbFinalWinner.TabIndex = 15;
            this.lbFinalWinner.Text = "In Prograss";
            this.lbFinalWinner.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label10.Location = new System.Drawing.Point(24, 252);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(185, 27);
            this.label10.TabIndex = 14;
            this.label10.Text = "Final Winner  :  ";
            // 
            // pbComputerImag
            // 
            this.pbComputerImag.BackColor = System.Drawing.SystemColors.WindowText;
            this.pbComputerImag.Location = new System.Drawing.Point(413, 43);
            this.pbComputerImag.Name = "pbComputerImag";
            this.pbComputerImag.Size = new System.Drawing.Size(127, 174);
            this.pbComputerImag.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbComputerImag.TabIndex = 4;
            this.pbComputerImag.TabStop = false;
            // 
            // pbPlayerImag
            // 
            this.pbPlayerImag.BackColor = System.Drawing.SystemColors.WindowText;
            this.pbPlayerImag.Location = new System.Drawing.Point(260, 43);
            this.pbPlayerImag.Name = "pbPlayerImag";
            this.pbPlayerImag.Size = new System.Drawing.Size(127, 174);
            this.pbPlayerImag.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPlayerImag.TabIndex = 3;
            this.pbPlayerImag.TabStop = false;
            // 
            // btnScissors
            // 
            this.btnScissors.BackColor = System.Drawing.Color.White;
            this.btnScissors.BackgroundImage = global::Rock_Paper_Scissors_Project.Properties.Resources.Scissors1;
            this.btnScissors.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnScissors.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnScissors.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnScissors.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnScissors.Location = new System.Drawing.Point(464, 252);
            this.btnScissors.Name = "btnScissors";
            this.btnScissors.Size = new System.Drawing.Size(76, 68);
            this.btnScissors.TabIndex = 2;
            this.btnScissors.Tag = "Scissors";
            this.btnScissors.UseVisualStyleBackColor = false;
            this.btnScissors.Click += new System.EventHandler(this.btnStartGame_Click);
            // 
            // btnPaper
            // 
            this.btnPaper.BackColor = System.Drawing.Color.White;
            this.btnPaper.BackgroundImage = global::Rock_Paper_Scissors_Project.Properties.Resources.Paper;
            this.btnPaper.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPaper.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnPaper.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnPaper.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaper.Location = new System.Drawing.Point(362, 252);
            this.btnPaper.Name = "btnPaper";
            this.btnPaper.Size = new System.Drawing.Size(76, 68);
            this.btnPaper.TabIndex = 1;
            this.btnPaper.Tag = "Paper";
            this.btnPaper.UseVisualStyleBackColor = false;
            this.btnPaper.Click += new System.EventHandler(this.btnStartGame_Click);
            // 
            // btnRock
            // 
            this.btnRock.BackColor = System.Drawing.Color.White;
            this.btnRock.BackgroundImage = global::Rock_Paper_Scissors_Project.Properties.Resources.Rock;
            this.btnRock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnRock.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnRock.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnRock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRock.Location = new System.Drawing.Point(260, 252);
            this.btnRock.Name = "btnRock";
            this.btnRock.Size = new System.Drawing.Size(76, 68);
            this.btnRock.TabIndex = 0;
            this.btnRock.Tag = "Rock";
            this.btnRock.UseVisualStyleBackColor = false;
            this.btnRock.Click += new System.EventHandler(this.btnStartGame_Click);
            // 
            // btnNextRound
            // 
            this.btnNextRound.BackColor = System.Drawing.Color.White;
            this.btnNextRound.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNextRound.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnNextRound.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNextRound.Location = new System.Drawing.Point(601, 262);
            this.btnNextRound.Name = "btnNextRound";
            this.btnNextRound.Size = new System.Drawing.Size(76, 49);
            this.btnNextRound.TabIndex = 16;
            this.btnNextRound.Text = "Next Round";
            this.btnNextRound.UseVisualStyleBackColor = false;
            this.btnNextRound.Click += new System.EventHandler(this.btnNextRound_Click);
            // 
            // lbNumberOfTimesPlayed
            // 
            this.lbNumberOfTimesPlayed.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNumberOfTimesPlayed.ForeColor = System.Drawing.Color.Aqua;
            this.lbNumberOfTimesPlayed.Location = new System.Drawing.Point(634, 175);
            this.lbNumberOfTimesPlayed.Name = "lbNumberOfTimesPlayed";
            this.lbNumberOfTimesPlayed.Size = new System.Drawing.Size(43, 19);
            this.lbNumberOfTimesPlayed.TabIndex = 17;
            this.lbNumberOfTimesPlayed.Text = "0";
            this.lbNumberOfTimesPlayed.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label12.Location = new System.Drawing.Point(619, 140);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(131, 19);
            this.label12.TabIndex = 18;
            this.label12.Text = "Round Played  ";
            // 
            // lbNumberOfRounds
            // 
            this.lbNumberOfRounds.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNumberOfRounds.ForeColor = System.Drawing.Color.Aqua;
            this.lbNumberOfRounds.Location = new System.Drawing.Point(672, 175);
            this.lbNumberOfRounds.Name = "lbNumberOfRounds";
            this.lbNumberOfRounds.Size = new System.Drawing.Size(56, 19);
            this.lbNumberOfRounds.TabIndex = 19;
            this.lbNumberOfRounds.Text = "/0";
            this.lbNumberOfRounds.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.WindowText;
            this.ClientSize = new System.Drawing.Size(841, 358);
            this.Controls.Add(this.lbNumberOfRounds);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.lbNumberOfTimesPlayed);
            this.Controls.Add(this.btnNextRound);
            this.Controls.Add(this.lbFinalWinner);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.lbDrawTimes);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lbComputerWinTimes);
            this.Controls.Add(this.lbPlayerWinTimes);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbPlayerWinColor);
            this.Controls.Add(this.lbComputerWinColor);
            this.Controls.Add(this.btnRestGame);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pbComputerImag);
            this.Controls.Add(this.pbPlayerImag);
            this.Controls.Add(this.btnScissors);
            this.Controls.Add(this.btnPaper);
            this.Controls.Add(this.btnRock);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "Rock Paper Scissors";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbComputerImag)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPlayerImag)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnRock;
        private System.Windows.Forms.Button btnPaper;
        private System.Windows.Forms.Button btnScissors;
        private System.Windows.Forms.PictureBox pbPlayerImag;
        private System.Windows.Forms.PictureBox pbComputerImag;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnRestGame;
        private System.Windows.Forms.Label lbComputerWinColor;
        private System.Windows.Forms.Label lbPlayerWinColor;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbPlayerWinTimes;
        private System.Windows.Forms.Label lbComputerWinTimes;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lbDrawTimes;
        private System.Windows.Forms.Label lbFinalWinner;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnNextRound;
        private System.Windows.Forms.Label lbNumberOfTimesPlayed;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lbNumberOfRounds;

    }
}

