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
    public partial class FAvtor : Form
    {
        public FAvtor()
        {
            InitializeComponent();
        }

        private void FAvtor_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "libaryDataSet.Автор". При необходимости она может быть перемещена или удалена.
            this.авторTableAdapter.Fill(this.libaryDataSet.Автор);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "libaryDataSet.Автор". При необходимости она может быть перемещена или удалена.
          

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.авторTableAdapter.Update(this.libaryDataSet.Автор);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            авторBindingSource.Filter = "[автор] LIKE'" + textBox1.Text + "%'";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            авторBindingSource.Filter = string.Empty;
            textBox1.Clear();
        }
    }
}
