namespace Bai09
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnTrai = new System.Windows.Forms.Button();
            this.btnPhai = new System.Windows.Forms.Button();
            this.lstMonDaChon = new System.Windows.Forms.ListBox();
            this.lstMonHoc = new System.Windows.Forms.ListBox();
            this.ckbNu = new System.Windows.Forms.CheckBox();
            this.ckbNam = new System.Windows.Forms.CheckBox();
            this.cbCN = new System.Windows.Forms.ComboBox();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.txtMSSV = new System.Windows.Forms.TextBox();
            this.dataSV = new System.Windows.Forms.DataGridView();
            this.mssvCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tenCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nganhCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gtCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.soMonCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataSV)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnXoa);
            this.groupBox1.Controls.Add(this.btnLuu);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btnTrai);
            this.groupBox1.Controls.Add(this.btnPhai);
            this.groupBox1.Controls.Add(this.lstMonDaChon);
            this.groupBox1.Controls.Add(this.lstMonHoc);
            this.groupBox1.Controls.Add(this.ckbNu);
            this.groupBox1.Controls.Add(this.ckbNam);
            this.groupBox1.Controls.Add(this.cbCN);
            this.groupBox1.Controls.Add(this.txtTen);
            this.groupBox1.Controls.Add(this.txtMSSV);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(907, 434);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông Tin Sinh Viên";
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(506, 388);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(134, 40);
            this.btnXoa.TabIndex = 15;
            this.btnXoa.Text = "Xóa Chọn";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(348, 388);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(152, 40);
            this.btnLuu.TabIndex = 14;
            this.btnLuu.Text = "Lưu Thông Tin";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(198, 226);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(234, 20);
            this.label5.TabIndex = 13;
            this.label5.Text = "Chọn Các Môn Học Tham Gia";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(198, 180);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 20);
            this.label4.TabIndex = 12;
            this.label4.Text = "Giới Tính";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(198, 124);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 20);
            this.label3.TabIndex = 11;
            this.label3.Text = "Chuyên Ngành";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(198, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 20);
            this.label2.TabIndex = 10;
            this.label2.Text = "Họ Tên";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(198, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 20);
            this.label1.TabIndex = 9;
            this.label1.Text = "Mã Sinh Viên";
            // 
            // btnTrai
            // 
            this.btnTrai.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnTrai.Location = new System.Drawing.Point(532, 329);
            this.btnTrai.Name = "btnTrai";
            this.btnTrai.Size = new System.Drawing.Size(53, 39);
            this.btnTrai.TabIndex = 8;
            this.btnTrai.Text = "<";
            this.btnTrai.UseVisualStyleBackColor = false;
            this.btnTrai.Click += new System.EventHandler(this.btnTrai_Click);
            // 
            // btnPhai
            // 
            this.btnPhai.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnPhai.Location = new System.Drawing.Point(532, 279);
            this.btnPhai.Name = "btnPhai";
            this.btnPhai.Size = new System.Drawing.Size(53, 39);
            this.btnPhai.TabIndex = 7;
            this.btnPhai.Text = ">";
            this.btnPhai.UseVisualStyleBackColor = false;
            this.btnPhai.Click += new System.EventHandler(this.btnPhai_Click);
            // 
            // lstMonDaChon
            // 
            this.lstMonDaChon.FormattingEnabled = true;
            this.lstMonDaChon.ItemHeight = 20;
            this.lstMonDaChon.Location = new System.Drawing.Point(607, 270);
            this.lstMonDaChon.Name = "lstMonDaChon";
            this.lstMonDaChon.Size = new System.Drawing.Size(282, 104);
            this.lstMonDaChon.TabIndex = 6;
            // 
            // lstMonHoc
            // 
            this.lstMonHoc.FormattingEnabled = true;
            this.lstMonHoc.ItemHeight = 20;
            this.lstMonHoc.Location = new System.Drawing.Point(223, 270);
            this.lstMonHoc.Name = "lstMonHoc";
            this.lstMonHoc.Size = new System.Drawing.Size(282, 104);
            this.lstMonHoc.TabIndex = 5;
            // 
            // ckbNu
            // 
            this.ckbNu.AutoSize = true;
            this.ckbNu.Location = new System.Drawing.Point(521, 180);
            this.ckbNu.Name = "ckbNu";
            this.ckbNu.Size = new System.Drawing.Size(52, 24);
            this.ckbNu.TabIndex = 4;
            this.ckbNu.Text = "Nữ";
            this.ckbNu.UseVisualStyleBackColor = true;
            this.ckbNu.CheckedChanged += new System.EventHandler(this.ckbNu_CheckedChanged);
            // 
            // ckbNam
            // 
            this.ckbNam.AutoSize = true;
            this.ckbNam.Location = new System.Drawing.Point(415, 180);
            this.ckbNam.Name = "ckbNam";
            this.ckbNam.Size = new System.Drawing.Size(66, 24);
            this.ckbNam.TabIndex = 3;
            this.ckbNam.Text = "Nam";
            this.ckbNam.UseVisualStyleBackColor = true;
            this.ckbNam.CheckedChanged += new System.EventHandler(this.ckbNam_CheckedChanged);
            // 
            // cbCN
            // 
            this.cbCN.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCN.FormattingEnabled = true;
            this.cbCN.Location = new System.Drawing.Point(415, 121);
            this.cbCN.Name = "cbCN";
            this.cbCN.Size = new System.Drawing.Size(329, 28);
            this.cbCN.TabIndex = 2;
            // 
            // txtTen
            // 
            this.txtTen.Location = new System.Drawing.Point(415, 74);
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(296, 27);
            this.txtTen.TabIndex = 1;
            // 
            // txtMSSV
            // 
            this.txtMSSV.Location = new System.Drawing.Point(415, 26);
            this.txtMSSV.Name = "txtMSSV";
            this.txtMSSV.Size = new System.Drawing.Size(158, 27);
            this.txtMSSV.TabIndex = 0;
            // 
            // dataSV
            // 
            this.dataSV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataSV.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.mssvCol,
            this.tenCol,
            this.nganhCol,
            this.gtCol,
            this.soMonCol});
            this.dataSV.Location = new System.Drawing.Point(12, 467);
            this.dataSV.Name = "dataSV";
            this.dataSV.RowHeadersWidth = 51;
            this.dataSV.RowTemplate.Height = 24;
            this.dataSV.Size = new System.Drawing.Size(907, 289);
            this.dataSV.TabIndex = 1;
            this.dataSV.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataSV_CellClick);
            // 
            // mssvCol
            // 
            this.mssvCol.HeaderText = "MSSV";
            this.mssvCol.MinimumWidth = 6;
            this.mssvCol.Name = "mssvCol";
            this.mssvCol.Width = 125;
            // 
            // tenCol
            // 
            this.tenCol.HeaderText = "Họ Tên";
            this.tenCol.MinimumWidth = 6;
            this.tenCol.Name = "tenCol";
            this.tenCol.Width = 175;
            // 
            // nganhCol
            // 
            this.nganhCol.HeaderText = "Chuyên Ngành";
            this.nganhCol.MinimumWidth = 6;
            this.nganhCol.Name = "nganhCol";
            this.nganhCol.Width = 175;
            // 
            // gtCol
            // 
            this.gtCol.HeaderText = "Giới Tính";
            this.gtCol.MinimumWidth = 6;
            this.gtCol.Name = "gtCol";
            this.gtCol.Width = 125;
            // 
            // soMonCol
            // 
            this.soMonCol.HeaderText = "Số Môn";
            this.soMonCol.MinimumWidth = 6;
            this.soMonCol.Name = "soMonCol";
            this.soMonCol.Width = 125;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(931, 768);
            this.Controls.Add(this.dataSV);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Nhập Liệu Sinh Viên";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataSV)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.TextBox txtMSSV;
        private System.Windows.Forms.CheckBox ckbNu;
        private System.Windows.Forms.CheckBox ckbNam;
        private System.Windows.Forms.ComboBox cbCN;
        private System.Windows.Forms.ListBox lstMonDaChon;
        private System.Windows.Forms.ListBox lstMonHoc;
        private System.Windows.Forms.Button btnPhai;
        private System.Windows.Forms.Button btnTrai;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.DataGridView dataSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn mssvCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn nganhCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn gtCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn soMonCol;
    }
}

