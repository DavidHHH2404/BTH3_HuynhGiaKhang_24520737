using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai03
{
    public partial class ChangeColor : Form
    {
        public ChangeColor()
        {
            InitializeComponent();

        }
        private void button1_Click(object sender, EventArgs e)
        {
            Random rand = new Random();

            int r = rand.Next(0, 256);
            int g = rand.Next(0, 256);
            int b = rand.Next(0, 256);

            this.BackColor = Color.FromArgb(r, g, b);
        }
    }
}
