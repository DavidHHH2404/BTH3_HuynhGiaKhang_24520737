using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai05
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            double a = double.Parse(textBox1.Text);
            double b = double.Parse(textBox2.Text);
            double sum = a + b;
            textBox3.Text = sum.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double hieu = double.Parse(textBox1.Text) - double.Parse(textBox2.Text);
            textBox3.Text = hieu.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double tich = double.Parse(textBox1.Text) * double.Parse(textBox2.Text);
            textBox3.Text = tich.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (double.Parse(textBox2.Text) == 0)
            {
                MessageBox.Show("Mẫu số không thể bằng 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            double thuong = double.Parse(textBox1.Text) / double.Parse(textBox2.Text);
            textBox3.Text = thuong.ToString();
        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            if (!double.TryParse(control.Text, out _))
            {
                this.errorProvider1.SetError(control, "Số không hợp lệ!");
            }
            else
            {
                this.errorProvider1.Clear();
            }
        }
    }
}
