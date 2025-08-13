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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            group(checkBox1);
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            group(checkBox2);
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            group(checkBox3);
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            group(checkBox4);
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            group(checkBox5);
        }

        private void group(CheckBox checkBox)
        {
            ////listBox1.Items.Add(checkBox.Text);
            //  if (checkBox.Checked == true)
            //  {
            //      listBox1.Items.Add(checkBox.Text);
            //  }
            //  else 
            //  {
            //      listBox1.Items.Remove(checkBox.Text);
            //  }

           
             //if ( checkBox.Checked) ? listBox1.Items.Remove(checkBox.Text) : listBox1.Items.Add(checkBox.Text);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
