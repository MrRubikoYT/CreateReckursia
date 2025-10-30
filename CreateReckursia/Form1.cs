using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CreateReckursia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void MyDraw(Graphics g, int N, int x, int y, int c, int z)
        {
            if (N == 0)
            {
                return;
            }
            else
            {
                g.DrawEllipse(new Pen(Brushes.Black, 2), c, z, x, y);
                x += 5;
                y += 5;
                c += 5;
                z += 5;
                N--;
                MyDraw(g, N, x, y, c, z);

            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            MyDraw(g, 100, 10, 10, 10, 10);
        }
    }
}
