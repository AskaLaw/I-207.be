using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DataOperations clsDataOperations = new DataOperations(); //класс для SQL таблицы

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e) //кнопка save
        {
            clsDataOperations.SaveAll();
        }

        private void Form1_Load(object sender, EventArgs e) //вызывает таблицу
        {
            dataGridView1.DataSource = clsDataOperations.GetData("Select * from students");
        }
        BindingSource bindingSource = new BindingSource(); //класс для объявление и создание экземпляра BindingSource — компонента-посредника между источником данных (DataTable) и потребителем (DataGridView).
        void GetData (string poisk) //счиает кол-во строчек //он загружает данные в таблицу и обновляет счётчик
        {
            dataGridView1.DataSource = clsDataOperations.GetData("Select * from students " + poisk); //Конкатенация строк → собирается SQL-запрос. Вызывает метод класса DataOperations → возвращает DataTable
            txtBingsourse.Text = $"{1} from {bindingSource.Count}"; //Привязывает таблицу к гриду — данные появляются на форме
        }

        private void button10_Click(object sender, EventArgs e) //RefreshDat передает пустую строку без фильтра
        {
            GetData("");
        }

        private void button9_Click(object sender, EventArgs e) //кнопка поиска/фильтроация
        {
            GetData("where Name Like '%" + button9.Text + "%'");
        }

    }
}
