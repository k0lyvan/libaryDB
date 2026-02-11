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
    public partial class FChitatel : Form
    {
        public FChitatel()
        {
            InitializeComponent();
        }

        private void FAvtor_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "libaryDataSet.Читатель". При необходимости она может быть перемещена или удалена.
            this.читательTableAdapter.Fill(this.libaryDataSet.Читатель);

           

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.читательTableAdapter.Update(this.libaryDataSet.Читатель);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            читательBindingSource.Filter = "[ФИО] LIKE'" + textBox1.Text + "%'";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            читательBindingSource.Filter = string.Empty;
            textBox1.Clear();
        }
    }
}
