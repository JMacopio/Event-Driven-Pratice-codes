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
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Wheat;
            this.Text = "Second Activity";
            //this.button1.Text = "SUM";
            //textBox1.Text = textBox2.Text = "0";
            //textBox3.Text = textBox4.Text = "0";
            //textBox5.Text = textBox6.Text = "0";
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //BackColor = Color.Red;
           

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            Calcu();
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            Calcu();
            //int a, b, c;

            //a = Convert.ToInt32(textBox1.Text);
            //b = Convert.ToInt32(textBox2.Text);
            //c = a + b;

            //textBox3.Text = c.ToString();
        }

        //private int Add(int a, int b, int c)
        //{
        //    c = a + b;
        //    return c;
        //}

        private void Calcu()
        {
            try
            {
                int a = Convert.ToInt32(textBox1.Text);
                int b = Convert.ToInt32(textBox2.Text);

                textBox3.Text = (a + b).ToString();
                textBox4.Text = (a - b).ToString();
                textBox5.Text = (a * b).ToString();

                if (b != 0)

                    textBox6.Text = (a / b).ToString();
            }
            catch (FormatException)
            {
                //MessageBox.Show(ex.Message); //para lumabas yung error
                textBox1.Text = textBox2.Text = "0";
            }

            //int a = Convert.ToInt32(textBox1.Text);
            //int b = Convert.ToInt32(textBox2.Text);

            //textBox3.Text = (a + b).ToString();
            //textBox4.Text = (a - b).ToString();
            //textBox5.Text = (a * b).ToString();

            //if (b != 0)

            //    textBox6.Text = (a / b).ToString();

        }

        private void textBox3_Leave(object sender, EventArgs e)
        {

        }

        private void textBox4_Leave(object sender, EventArgs e)
        {

        }

        private void textBox5_Leave(object sender, EventArgs e)
        {

        }

        private void textBox6_Leave(object sender, EventArgs e)
        {

        }
    }
}
