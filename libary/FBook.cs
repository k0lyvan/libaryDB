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
    public partial class FBook : Form
    {
        public FBook()
        {
            InitializeComponent();
        }

        private void FAvtor_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "libaryDataSet.Издательство". При необходимости она может быть перемещена или удалена.
            this.издательствоTableAdapter.Fill(this.libaryDataSet.Издательство);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "libaryDataSet.Автор". При необходимости она может быть перемещена или удалена.
            this.авторTableAdapter.Fill(this.libaryDataSet.Автор);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "libaryDataSet.Книга". При необходимости она может быть перемещена или удалена.
            this.книгаTableAdapter.Fill(this.libaryDataSet.Книга);



        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.книгаTableAdapter.Update(this.libaryDataSet.Книга);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(radioButton1.Checked)
            {
                книгаBindingSource.Filter = "[название] LIKE'" + textBox1.Text + "%'";
            }
            else
                if(radioButton2.Checked)
            {
                // Создаем строку соединения с базой данных
                string connectstring = "Data source = 408-005; Initial Catalog = libary_kolybanov; Integrated Security = True";
                // Создаем объект подключения
                SqlConnection myConnection = new SqlConnection(connectstring);
                // Открываем подключение
                myConnection.Open();
                //Создаем строковую переменную, в которой хранится текст запроса
                string query = "SELECT код_автора from автор where автор = @s1";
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
                    книгаBindingSource.Filter = "код_автора = " + command.ExecuteScalar().ToString();
                //Закрываем подключение
                myConnection.Close();

            }
            else
                  if(radioButton3.Checked)
                {
                // Создаем строку соединения с базой данных
                string connectstring = "Data source = 408-005; Initial Catalog = libary_kolybanov; Integrated Security = True";
                // Создаем объект подключения
                SqlConnection myConnection = new SqlConnection(connectstring);
                // Открываем подключение
                myConnection.Open();
                //Создаем строковую переменную, в которой хранится текст запроса
                string query = "SELECT код_издательства from издательство where название = @s1";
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
                книгаBindingSource.Filter = "код_издательства = " + command.ExecuteScalar().ToString();
                //Закрываем подключение
                myConnection.Close();

            }


        }

        private void button3_Click(object sender, EventArgs e)
        {
            книгаBindingSource.Filter = string.Empty;
            textBox1.Clear();
        }
    }
}
