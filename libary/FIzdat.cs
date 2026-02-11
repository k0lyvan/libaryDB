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
    public partial class FIzdatel : Form
    {
        public FIzdatel()
        {
            InitializeComponent();
        }

        private void FAvtor_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "libaryDataSet.Издательство". При необходимости она может быть перемещена или удалена.
            this.издательствоTableAdapter.Fill(this.libaryDataSet.Издательство);
           
         

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.издательствоTableAdapter.Update(this.libaryDataSet.Издательство);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            издательствоBindingSource.Filter = "[название] LIKE'" + textBox1.Text + "%'";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            издательствоBindingSource.Filter = string.Empty;
            textBox1.Clear();
        }
    }
}
