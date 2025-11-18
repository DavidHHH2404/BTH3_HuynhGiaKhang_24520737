using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            KhoiTao("");
        }

        private void KhoiTao(string suKien)
        {
            string noiDung = suKien;
            listBox1.Items.Add(noiDung);
            listBox1.SelectedIndex = listBox1.Items.Count - 1;
        }
        
        private void KhoiTao_Load(object sender, EventArgs e)
        {
            KhoiTao("Form Load");
        }
        
        private void KhoiTao_Shown(object sender, EventArgs e)
        {
            KhoiTao("Form Shown");
        }
        private void KhoiTao_Activated(object sender, EventArgs e)
        {
            KhoiTao("Form Activated");
        }
        private void KhoiTao_Deactivate(object sender, EventArgs e)
        {
            KhoiTao("Form Deactivate");
        }

        private void KhoiTao_FormClosing(object sender, FormClosingEventArgs e)
        {
            KhoiTao("Form Closing");
            DialogResult traLoi = MessageBox.Show("Xác nhận đóng Form?", "Xác nhận", MessageBoxButtons.YesNo);

            if (traLoi == DialogResult.No)
            {
                e.Cancel = true; 
                KhoiTao("Đã hủy đóng Form.");
            }
        }

        private void KhoiTao_FormClosed(object sender, FormClosedEventArgs e)
        {
            MessageBox.Show("Form Closed");
        }
    }
}
