using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2ndActivity
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            loadStudents();
        }

        private void loadStudents()
        {
            dataGridView1.Rows.Add("Christian", "XIAOMI");
            dataGridView1.Rows.Add("Rhud", "XIAOMI");
            dataGridView1.Rows.Add("John Carlo", "XIAOMI");
            dataGridView1.Rows.Add("Peejay", "XIAOMI");
            dataGridView1.Rows.Add("dabe", "XIAOMI");
            dataGridView1.Rows.Add("kups", "XIAOMI");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //add in datagrid2
            dataGridView2.Rows.Add(dataGridView1.SelectedRows[0].Cells[0].Value.ToString(),
                dataGridView1.SelectedRows[0].Cells[1].Value.ToString());
            //remove in datagrid1
            dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(dataGridView2.SelectedRows[0].Cells[0].Value.ToString(),
                dataGridView2.SelectedRows[0].Cells[1].Value.ToString());

            dataGridView2.Rows.RemoveAt(dataGridView2.SelectedRows[0].Index);
        }
    }
}
