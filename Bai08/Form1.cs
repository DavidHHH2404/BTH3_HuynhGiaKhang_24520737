using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai08
{
    public partial class Form1 : Form
    {
        int selectedIndex = -1;
        public Form1()
        {
            InitializeComponent();
        }
        private ListViewItem TimKiem(string STK)
        {
            foreach (ListViewItem item in dsKH.Items)
            {
                if (item.SubItems[1].Text == STK)
                    return item;
            }
            return null;
        }

        private void CapNhatTongTien()
        {
            long tongTien = 0;
            foreach(ListViewItem item in dsKH.Items)
            {
                tongTien += long.Parse(item.SubItems[4].Text);
            }
            txtSoTien.Text = tongTien.ToString("N0");
        }

        private void CapNhatSTT()
        {
            for(int i = 0; i < dsKH.Items.Count; i++)
            {
                dsKH.Items[i].SubItems[0].Text = (i + 1).ToString();
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtSTK.Text == "" || txtTKH.Text == "" || txtDCKH.Text == "" || txtSoTien.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long soTienNhap;
            if (!long.TryParse(txtSoTien.Text, out soTienNhap))
            {
                MessageBox.Show("Số tiền không hợp lệ!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSoTien.Focus();
                txtSoTien.SelectAll();
                return;
            }

            if (soTienNhap < 0)
            {
                MessageBox.Show("Số tiền không được nhỏ hơn 0!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSoTien.Focus();
                return;
            }

            if (selectedIndex == -1)
            {
                int stt = dsKH.Items.Count + 1;
                ListViewItem newItem = new ListViewItem(stt.ToString()); 
                newItem.SubItems.Add(txtSTK.Text);   
                newItem.SubItems.Add(txtTKH.Text);   
                newItem.SubItems.Add(txtDCKH.Text);  
                newItem.SubItems.Add(txtSoTien.Text);

                dsKH.Items.Add(newItem);
                MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                ListViewItem item = dsKH.Items[selectedIndex];

                item.SubItems[1].Text = txtSTK.Text;
                item.SubItems[2].Text = txtTKH.Text;
                item.SubItems[3].Text = txtDCKH.Text;
                item.SubItems[4].Text = txtSoTien.Text;

            }

            CapNhatTongTien();
            XoaTrangThongTin(); 
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            ListViewItem itemCanXoa = null;


            if (selectedIndex != -1)
            {
                itemCanXoa = dsKH.Items[selectedIndex];
            }
            else if (txtSTK.Text.Trim() != "")
            {
                itemCanXoa = TimKiem(txtSTK.Text);
            }

            if (itemCanXoa != null)
            {
                string stk = itemCanXoa.SubItems[1].Text;

                DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản " + stk + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    dsKH.Items.Remove(itemCanXoa);

                    CapNhatSTT();
                    CapNhatTongTien();
                    MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    XoaTrangThongTin();
                }
            }
            else
            {
                if (selectedIndex == -1 && txtSTK.Text.Trim() == "")
                {
                    MessageBox.Show("Vui lòng chọn dòng cần xóa hoặc nhập số tài khoản cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy số tài khoản cần xóa", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dsKH_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dsKH.SelectedItems.Count > 0)
            {
                selectedIndex = dsKH.SelectedItems[0].Index;

                ListViewItem item = dsKH.SelectedItems[0];
                txtSTK.Text = item.SubItems[1].Text;
                txtTKH.Text = item.SubItems[2].Text;
                txtDCKH.Text = item.SubItems[3].Text;
                txtSoTien.Text = item.SubItems[4].Text;
            }
        }

        private void XoaTrangThongTin()
        {
            selectedIndex = -1;
            if (dsKH.SelectedItems.Count > 0)
            {
                dsKH.SelectedItems[0].Selected = false;
            }
            txtSTK.Text = "";
            txtTKH.Text = "";
            txtDCKH.Text = "";
            txtSoTien.Text = "";
            txtSTK.Focus();
        }
    }
}
