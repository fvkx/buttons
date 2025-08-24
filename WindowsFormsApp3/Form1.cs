using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        Random random = new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

             
            

            int xpos = random.Next(100,800);
            int ypos = random.Next(100,800);

            button1.Location = new Point(xpos, ypos); // Moves the button to a new position

        }

        private void button2_MoveHover(object sender, EventArgs e)
        {
            int xpos = random.Next(100, 500);
            int ypos = random.Next(100, 500);

            button2.Location = new Point(xpos, ypos);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("correct");
        }
    }
}
