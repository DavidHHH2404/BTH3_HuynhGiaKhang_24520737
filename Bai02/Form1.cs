using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai02
{
    public partial class Form1 : Form
    {
        private Random rand = new Random();
        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            string Text = "Paint Event";
            Font font = new Font("Arial", 24, FontStyle.Bold);  
            int r = rand.Next(0, 256);
            int g = rand.Next(0, 256);
            int b = rand.Next(0, 256);
            Color randColor = Color.FromArgb(r, g, b);
            Brush brush = new SolidBrush(randColor);
            int W = ClientSize.Width;
            int H = ClientSize.Height;

            int x = rand.Next(0, W - 200);
            int y = rand.Next(0, H - 50);

            e.Graphics.DrawString(Text, font, brush, x, y);
        }

        private void Form1_Click(object sender, EventArgs e)
        {
            Invalidate();
        }
    }
}
