using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2ndActivity
{
    public partial class Form3 : Form
    {
        OpenFileDialog ofd = new OpenFileDialog();
        public Form3()
        {
            InitializeComponent();
            ofd.Filter = "Image | *.png;";
        }

        private void button1_Click(object sender, EventArgs e)
        {
          if(ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = null;
        }
    }
}
