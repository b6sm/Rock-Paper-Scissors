using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rock_Paper_Scissors_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lbNumberOfRounds.Text = "/" + this.Tag.ToString();
            lbNumberOfRounds.Tag = this.Tag;
        }

        private void btnRestGame_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want To Rest Game ??", "Warnning", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                lbComputerWinColor.ForeColor = Color.White;
                lbPlayerWinColor.ForeColor = Color.White;

                lbComputerWinTimes.Text = "0";
                lbDrawTimes.Text = "0";
                lbPlayerWinTimes.Text = "0";

                lbFinalWinner.Text = "In Progress";

                lbNumberOfRounds.Text = "/0";
                lbNumberOfRounds.Tag = "0";
                
                btnRock.Visible = true;
                btnPaper.Visible = true;
                btnScissors.Visible = true;

                this.Close();
            }
                
        }

        private void PlayerImag(string Choice)
        {

            if (Choice == "Rock")
            {
                pbPlayerImag.Image = Properties.Resources.Rock;
            }
            else if (Choice == "Paper")
            {
                pbPlayerImag.Image = Properties.Resources.Paper;
            }
            else
            {
                pbPlayerImag.Image = Properties.Resources.Scissors1;
            }

        }

        private void ComputerImag(string Choice)
        {

            if (Choice == "Rock")
            {
                pbComputerImag.Image = Properties.Resources.Rock;
            }
            else if (Choice == "Paper")
            {
                pbComputerImag.Image = Properties.Resources.Paper;
            }
            else
            {
                pbComputerImag.Image = Properties.Resources.Scissors1;
            }

        }

        enum enComputerChoice
        {
            Rock=1,Paper=2,Scissors=3
        }

        private string ComputerRandomChoice()
        {

            Random rndComputerChoice = new Random();
            enComputerChoice Choice = (enComputerChoice)rndComputerChoice.Next(1, 4);
            return Choice.ToString();

        }

        private void CheckWhoWinThisRound(string Player, string Computer)
        {
            if ((Player == enComputerChoice.Rock.ToString() && Computer == enComputerChoice.Scissors.ToString()) ||
                (Player == enComputerChoice.Paper.ToString() && Computer == enComputerChoice.Rock.ToString()) ||
                (Player == enComputerChoice.Scissors.ToString() && Computer == enComputerChoice.Paper.ToString()))
            {
                lbComputerWinColor.ForeColor = Color.Red;
                lbPlayerWinColor.ForeColor = Color.LimeGreen;

                lbPlayerWinTimes.Text = (Convert.ToByte(lbPlayerWinTimes.Text) + 1).ToString();

            }

            else if ((Player == enComputerChoice.Scissors.ToString() && Computer == enComputerChoice.Rock.ToString()) ||
                (Player == enComputerChoice.Rock.ToString() && Computer == enComputerChoice.Paper.ToString()) ||
                (Player == enComputerChoice.Paper.ToString() && Computer == enComputerChoice.Scissors.ToString()))
            {
                lbComputerWinColor.ForeColor = Color.LimeGreen;
                lbPlayerWinColor.ForeColor =  Color.Red;

                lbComputerWinTimes.Text = (Convert.ToByte(lbComputerWinTimes.Text) + 1).ToString();

            }
            else
            {
                lbComputerWinColor.ForeColor = Color.Gold;
                lbPlayerWinColor.ForeColor = Color.Gold;

                lbDrawTimes.Text = (Convert.ToByte(lbDrawTimes.Text) + 1).ToString();
            }
        }

        private void UpdateResult(Button btn)
        {
            btnRock.Enabled = false;
            btnPaper.Enabled = false;
            btnScissors.Enabled = false;

            string PlayerChoice = btn.Tag.ToString();
            string ComputerChoice = ComputerRandomChoice();

            PlayerImag(PlayerChoice);
            ComputerImag(ComputerChoice);

            CheckWhoWinThisRound(PlayerChoice, ComputerChoice);

            

            


        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            UpdateResult((Button)sender);
        }

        private void btnNextRound_Click(object sender, EventArgs e)
        {
            if (lbNumberOfTimesPlayed.Text == lbNumberOfRounds.Tag.ToString())
            {
                MessageBox.Show("The Game Is End !! ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                return;
            }

            

            if (pbPlayerImag.Image == default(Image))
            {
                MessageBox.Show("You Didn't Chooce yet !! ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            btnRock.Enabled = true;
            btnPaper.Enabled = true;
            btnScissors.Enabled = true;


            if (Convert.ToByte(lbNumberOfTimesPlayed.Text) == Convert.ToByte(lbNumberOfRounds.Tag) - 1)
            {
                MessageBox.Show("The Game is End !! ", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (Convert.ToByte(lbComputerWinTimes.Text) > Convert.ToByte(lbPlayerWinTimes.Text))
                {
                    lbComputerWinTimes.ForeColor = Color.LimeGreen;
                    lbPlayerWinTimes.ForeColor = Color.Red;

                    lbFinalWinner.Text = "Computer";
                    lbFinalWinner.ForeColor = Color.Red;

                }
                else if (Convert.ToByte(lbComputerWinTimes.Text) < Convert.ToByte(lbPlayerWinTimes.Text))
                {
                    lbComputerWinTimes.ForeColor = Color.Red;
                    lbPlayerWinTimes.ForeColor =  Color.LimeGreen;

                    lbFinalWinner.Text = "Player";
                    lbFinalWinner.ForeColor = Color.LimeGreen;
                }
                else
                {
                    lbComputerWinTimes.ForeColor = Color.Gold;
                    lbPlayerWinTimes.ForeColor = Color.Gold;

                    lbFinalWinner.Text = "Draw";
                    lbFinalWinner.ForeColor = Color.Gold;
                }
                btnRock.Visible = false;
                btnPaper.Visible = false;
                btnScissors.Visible = false;


            }
            else
            {
                

                pbComputerImag.Image = default(Image);
                pbPlayerImag.Image = default(Image);

                lbPlayerWinColor.ForeColor = Color.White;
                lbComputerWinColor.ForeColor = Color.White;

                
            }

            lbNumberOfTimesPlayed.Text = (Convert.ToByte(lbNumberOfTimesPlayed.Text) + 1).ToString();

            

        }
    }
}
