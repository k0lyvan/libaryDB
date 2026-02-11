using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace libary
{
    public partial class FVidacha : Form
    {
        public FVidacha()
        {
            InitializeComponent();
        }

        private void FAvtor_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "libaryDataSet.Читатель". При необходимости она может быть перемещена или удалена.
            this.читательTableAdapter.Fill(this.libaryDataSet.Читатель);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "libaryDataSet.Книга". При необходимости она может быть перемещена или удалена.
            this.книгаTableAdapter.Fill(this.libaryDataSet.Книга);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "libaryDataSet.Выдача". При необходимости она может быть перемещена или удалена.
            this.выдачаTableAdapter.Fill(this.libaryDataSet.Выдача);
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.выдачаTableAdapter.Update(this.libaryDataSet.Выдача);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                try
                {
                    выдачаBindingSource.Filter = "[дата_выдачи] ='" + textBox1.Text + "'";
                }
                catch
                {
                    MessageBox.Show("Не найден", "ошибка поиска");
                }
                    
                
            }
            else
               if (radioButton2.Checked)
            {
                // Создаем строку соединения с базой данных
                string connectstring = "Data source = 408-005; Initial Catalog = libary_kolybanov; Integrated Security = True";
                // Создаем объект подключения
                SqlConnection myConnection = new SqlConnection(connectstring);
                // Открываем подключение
                myConnection.Open();
                //Создаем строковую переменную, в которой хранится текст запроса
                string query = "SELECT код_книги from книга where название = @s1";
                SqlCommand command = new SqlCommand(query, myConnection);
                //Создаем параметр и добавляем его в команду
                SqlParameter nameParam1 = new SqlParameter("@s1", textBox1.Text);
                command.Parameters.Add(nameParam1);
                // Задаем текст команды
                command.CommandText = query;
                int TestOuput = Convert.ToInt32(command.ExecuteScalar());
                if (TestOuput == 0)
                    MessageBox.Show("Не найден", "ошибка поиска");
                else
                    //Устанавливаем фильтр, используя в нем результат выполнения команды-запроса
                    выдачаBindingSource.Filter = "код_книги = " + command.ExecuteScalar().ToString();
                //Закрываем подключение
                myConnection.Close();

            }
            else
                 if (radioButton3.Checked)
            {
                // Создаем строку соединения с базой данных
                string connectstring = "Data source = 408-005; Initial Catalog = libary_kolybanov; Integrated Security = True";
                // Создаем объект подключения
                SqlConnection myConnection = new SqlConnection(connectstring);
                // Открываем подключение
                myConnection.Open();
                //Создаем строковую переменную, в которой хранится текст запроса
                string query = "SELECT код_читателя from читатель where ФИО = @s1";
                SqlCommand command = new SqlCommand(query, myConnection);
                //Создаем параметр и добавляем его в команду
                SqlParameter nameParam1 = new SqlParameter("@s1", textBox1.Text);
                command.Parameters.Add(nameParam1);
                // Задаем текст команды
                command.CommandText = query;
                int TestOuput = Convert.ToInt32(command.ExecuteScalar());
                if (TestOuput == 0)
                    MessageBox.Show("Не найден", "ошибка поиска");
                else
                    //Устанавливаем фильтр, используя в нем результат выполнения команды-запроса
                    выдачаBindingSource.Filter = "код_читателя = " + command.ExecuteScalar().ToString();
                //Закрываем подключение
                myConnection.Close();

            }


           
        }

        private void button3_Click(object sender, EventArgs e)
        {
            выдачаBindingSource.Filter = string.Empty;
            textBox1.Clear();
        }
    }
}
