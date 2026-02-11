using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace libary
{
    public partial class FMenu : Form
    {
        public FMenu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FAvtor newFormAv = new FAvtor();
            newFormAv.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FIzdatel FormIzd = new FIzdatel();
            FormIzd.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FChitatel FormChit = new FChitatel();
            FormChit.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FVidacha FormVidacha = new FVidacha();
            FormVidacha.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FBook FormB = new FBook();
            FormB.Show();
        }
    }
}
