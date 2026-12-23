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
        DataOperations clsDataOperations = new DataOperations();

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            clsDataOperations.SaveAll();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = clsDataOperations.GetData("Select * from students");
        }
    }
}
