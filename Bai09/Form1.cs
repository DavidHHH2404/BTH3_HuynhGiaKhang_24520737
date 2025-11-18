using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai09
{
    public partial class Form1 : Form
    {
        int selectedRowIndex = -1;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbCN.Items.Add("Hệ thống thông tin");
            cbCN.Items.Add("Kỹ thuật phần mềm");
            cbCN.Items.Add("Mạng máy tính và truyền thông dữ liệu");
            cbCN.Items.Add("Trí tuệ nhân tạo");
            cbCN.Items.Add("Khoa học máy tính");
            cbCN.Items.Add("An toàn thông tin");
            cbCN.Items.Add("Kỹ thuật máy tính");
            cbCN.Items.Add("Công nghệ thông tin");
            cbCN.Items.Add("Khoa học dữ liệu");

            lstMonHoc.Items.Add("Giải tích");
            lstMonHoc.Items.Add("Đại số tuyến tính");
            lstMonHoc.Items.Add("Nhập môn lập trình");
            lstMonHoc.Items.Add("Toán rời rạc");
            lstMonHoc.Items.Add("Cơ sở dữ liệu");
            lstMonHoc.Items.Add("Cấu trúc dữ liệu");
            lstMonHoc.Items.Add("Lập trình trực quan");
            lstMonHoc.Items.Add("Tiếng Anh chuyên ngành");
        }

        private void btnPhai_Click(object sender, EventArgs e)
        {
            if (lstMonHoc.SelectedIndex == -1)
            {
                return;
            }

            if (lstMonHoc.SelectedItems != null)
            {
                lstMonDaChon.Items.Add(lstMonHoc.SelectedItem.ToString());
                lstMonHoc.Items.Remove(lstMonHoc.SelectedItem);
            }
        }

        private void btnTrai_Click(object sender, EventArgs e)
        {
            if (lstMonDaChon.SelectedIndex == -1)
            {
                return;
            }

            if (lstMonDaChon.SelectedItems != null)
            {
                lstMonHoc.Items.Add(lstMonDaChon.SelectedItem.ToString());
                lstMonDaChon.Items.Remove(lstMonDaChon.SelectedItem);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMSSV.Text == "" || txtTen.Text == "" || (!ckbNam.Checked && !ckbNu.Checked) || cbCN.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMSSV.Focus();
                return;
            }

            string mssv = txtMSSV.Text;
            string ten = txtTen.Text;
            string chuyenNganh = cbCN.SelectedItem.ToString();
            string gioiTinh = ckbNam.Checked ? "Nam" : "Nữ";
            int soMon = lstMonDaChon.Items.Count;

            if (selectedRowIndex == -1)
            {
                dataSV.Rows.Add(mssv, ten, chuyenNganh, gioiTinh, soMon);
            }
            else
            {
                dataSV.Rows[selectedRowIndex].Cells[0].Value = mssv;
                dataSV.Rows[selectedRowIndex].Cells[1].Value = ten;
                dataSV.Rows[selectedRowIndex].Cells[2].Value = chuyenNganh;
                dataSV.Rows[selectedRowIndex].Cells[3].Value = gioiTinh;
                dataSV.Rows[selectedRowIndex].Cells[4].Value = soMon;

            }

            ResetForm();
        }

        private void ckbNam_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbNam.Checked)
            {
                ckbNu.Checked = false;
            }
        }

        private void ckbNu_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbNu.Checked)
            {
                ckbNam.Checked = false;
            }
        }
        private void ResetForm()
        {
            selectedRowIndex = -1;

            txtMSSV.Text = "";
            txtTen.Text = "";
            cbCN.SelectedIndex = -1;
            ckbNam.Checked = false;
            ckbNu.Checked = false;
            lstMonDaChon.Items.Clear();

            lstMonHoc.Items.Clear();
            lstMonHoc.Items.Add("Giải tích");
            lstMonHoc.Items.Add("Đại số tuyến tính");
            lstMonHoc.Items.Add("Nhập môn lập trình");
            lstMonHoc.Items.Add("Toán rời rạc");
            lstMonHoc.Items.Add("Cơ sở dữ liệu");
            lstMonHoc.Items.Add("Cấu trúc dữ liệu");
            lstMonHoc.Items.Add("Lập trình trực quan");
            lstMonHoc.Items.Add("Tiếng Anh chuyên ngành");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataSV.SelectedRows.Count > 0)
            {
                DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    foreach (DataGridViewRow row in dataSV.SelectedRows)
                    {
                        if (!row.IsNewRow)
                            dataSV.Rows.RemoveAt(row.Index);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK);
            }
        }

        private void dataSV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1 || e.RowIndex >= dataSV.Rows.Count - 1 && dataSV.Rows[e.RowIndex].IsNewRow)
            {
                return;
            }

            selectedRowIndex = e.RowIndex;

            DataGridViewRow row = dataSV.Rows[e.RowIndex];
            txtMSSV.Text = row.Cells[0].Value.ToString();
            txtTen.Text = row.Cells[1].Value.ToString();
            cbCN.SelectedItem = row.Cells[2].Value.ToString();

            string gioiTinh = row.Cells[3].Value.ToString();
            if (gioiTinh == "Nam")
            {
                ckbNam.Checked = true;
                ckbNu.Checked = false;
            }
            else
            {
                ckbNam.Checked = false;
                ckbNu.Checked = true;
            }

            lstMonDaChon.Items.Clear();
        }
    }
}
