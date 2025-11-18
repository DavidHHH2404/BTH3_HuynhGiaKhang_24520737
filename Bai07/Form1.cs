using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai07
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Ghe_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (btn.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được bán.", "Thông báo", MessageBoxButtons.OK);
                return;
            }

            if (btn.BackColor == Color.White)
            {
                btn.BackColor = Color.Blue;
            }
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            int TongTien = 0;

            foreach(Control c in grpGhe.Controls)
            {
                if (c is Button)
                {
                    Button btn = (Button)c;
                    if (btn.BackColor == Color.Blue)
                    {
                        btn.BackColor = Color.Yellow;

                        int soGhe = int.Parse(btn.Text);
                        int giaVe = LayGiaVe(soGhe);

                        TongTien += giaVe;
                    }
                }
            }

            label2.Text = TongTien.ToString("#,##0");
        }

        private int LayGiaVe(int soGhe)
        {
            if (soGhe <= 5) return 5000;       // Lô A (1-5)
            if (soGhe <= 10) return 6500;      // Lô B (6-10)
            return 8000;                       // Lô C (11-15)
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            foreach(Control c in grpGhe.Controls)
            {
                if (c is Button)
                {
                    Button btn = (Button)c;
                    if (btn.BackColor == Color.Blue)
                    {
                        btn.BackColor = Color.White;
                    }
                }
            }
            label2.Text = "0";
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
