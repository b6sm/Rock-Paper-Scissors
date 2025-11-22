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
    public partial class Start_Rock_Paper_Scissor : Form
    {
        public Start_Rock_Paper_Scissor()
        {
            InitializeComponent();
        }

        private void btnRock_Click(object sender, EventArgs e)
        {
            Form frm = new Form1();
            frm.Tag = numericUpDown1.Value.ToString();
            frm.ShowDialog();
            numericUpDown1.Value = 1;
        }

        private void Start_Rock_Paper_Scissor_Load(object sender, EventArgs e)
        {

        }
    }
}
