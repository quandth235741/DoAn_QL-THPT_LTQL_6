namespace QuanLyDiemTHPT
{
    partial class frmTKB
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
            txtThu = new System.Windows.Forms.TextBox();
            cboMonHoc = new System.Windows.Forms.ComboBox();
            label9 = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            txtTimKiem = new System.Windows.Forms.TextBox();
            txtTiet = new System.Windows.Forms.TextBox();
            btnSua = new System.Windows.Forms.Button();
            btnThoat = new System.Windows.Forms.Button();
            btnTaiLai = new System.Windows.Forms.Button();
            btnHuy = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            btnThem = new System.Windows.Forms.Button();
            cboDSLop = new System.Windows.Forms.ComboBox();
            label2 = new System.Windows.Forms.Label();
            dataGridView1 = new System.Windows.Forms.DataGridView();
            Thu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Lop = new System.Windows.Forms.DataGridViewTextBoxColumn();
            MonHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Tiet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            GiaoVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            label1 = new System.Windows.Forms.Label();
            btnTimKiem = new System.Windows.Forms.Button();
            btnLuu = new System.Windows.Forms.Button();
            btnXuatExcel = new System.Windows.Forms.Button();
            btnNhapExcel = new System.Windows.Forms.Button();
            cboGiaoVien = new System.Windows.Forms.ComboBox();
            cboLop = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtThu
            // 
            txtThu.Location = new System.Drawing.Point(276, 564);
            txtThu.Name = "txtThu";
            txtThu.Size = new System.Drawing.Size(250, 31);
            txtThu.TabIndex = 192;
            // 
            // cboMonHoc
            // 
            cboMonHoc.FormattingEnabled = true;
            cboMonHoc.Location = new System.Drawing.Point(276, 638);
            cboMonHoc.Name = "cboMonHoc";
            cboMonHoc.Size = new System.Drawing.Size(250, 33);
            cboMonHoc.TabIndex = 190;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new System.Drawing.Point(181, 717);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(89, 25);
            label9.TabIndex = 189;
            label9.Text = "Giáo viên:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(226, 680);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(44, 25);
            label8.TabIndex = 188;
            label8.Text = "Tiết:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new System.Drawing.Point(224, 567);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(46, 25);
            label7.TabIndex = 187;
            label7.Text = "Thứ:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(224, 604);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(46, 25);
            label6.TabIndex = 186;
            label6.Text = "Lớp:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(183, 642);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(87, 25);
            label5.TabIndex = 185;
            label5.Text = "Môn học:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new System.Drawing.Point(881, 81);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new System.Drawing.Size(220, 31);
            txtTimKiem.TabIndex = 184;
            // 
            // txtTiet
            // 
            txtTiet.Location = new System.Drawing.Point(276, 677);
            txtTiet.Name = "txtTiet";
            txtTiet.Size = new System.Drawing.Size(250, 31);
            txtTiet.TabIndex = 193;
            // 
            // btnSua
            // 
            btnSua.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnSua.Location = new System.Drawing.Point(917, 565);
            btnSua.Name = "btnSua";
            btnSua.Size = new System.Drawing.Size(126, 45);
            btnSua.TabIndex = 182;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnThoat.Location = new System.Drawing.Point(917, 693);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new System.Drawing.Size(126, 45);
            btnThoat.TabIndex = 181;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click_1;
            // 
            // btnTaiLai
            // 
            btnTaiLai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnTaiLai.Location = new System.Drawing.Point(616, 628);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new System.Drawing.Size(126, 45);
            btnTaiLai.TabIndex = 180;
            btnTaiLai.Text = "Tải lại";
            btnTaiLai.UseVisualStyleBackColor = true;
            btnTaiLai.Click += btnTaiLai_Click;
            // 
            // btnHuy
            // 
            btnHuy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnHuy.Location = new System.Drawing.Point(764, 628);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new System.Drawing.Size(126, 45);
            btnHuy.TabIndex = 179;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnXoa.Location = new System.Drawing.Point(917, 628);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new System.Drawing.Size(126, 45);
            btnXoa.TabIndex = 178;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnThem.Location = new System.Drawing.Point(616, 565);
            btnThem.Name = "btnThem";
            btnThem.Size = new System.Drawing.Size(126, 45);
            btnThem.TabIndex = 177;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // cboDSLop
            // 
            cboDSLop.FormattingEnabled = true;
            cboDSLop.Location = new System.Drawing.Point(90, 77);
            cboDSLop.Name = "cboDSLop";
            cboDSLop.Size = new System.Drawing.Size(120, 33);
            cboDSLop.TabIndex = 174;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = System.Drawing.Color.Transparent;
            label2.Location = new System.Drawing.Point(1, 80);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(89, 25);
            label2.TabIndex = 173;
            label2.Text = "Chọn lớp:";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { Thu, Lop, MonHoc, Tiet, GiaoVien });
            dataGridView1.Location = new System.Drawing.Point(-2, 114);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new System.Drawing.Size(1234, 434);
            dataGridView1.TabIndex = 172;
            dataGridView1.CellContentClick += dataGridView1_CellClick;
            // 
            // Thu
            // 
            Thu.DataPropertyName = "Thu";
            Thu.HeaderText = "Thứ";
            Thu.MinimumWidth = 8;
            Thu.Name = "Thu";
            // 
            // Lop
            // 
            Lop.DataPropertyName = "Lop";
            Lop.HeaderText = "Lớp";
            Lop.MinimumWidth = 8;
            Lop.Name = "Lop";
            // 
            // MonHoc
            // 
            MonHoc.DataPropertyName = "MonHoc";
            MonHoc.HeaderText = "Môn học";
            MonHoc.MinimumWidth = 8;
            MonHoc.Name = "MonHoc";
            // 
            // Tiet
            // 
            Tiet.DataPropertyName = "Tiet";
            Tiet.HeaderText = "Tiết";
            Tiet.MinimumWidth = 8;
            Tiet.Name = "Tiet";
            // 
            // GiaoVien
            // 
            GiaoVien.DataPropertyName = "GiaoVien";
            GiaoVien.HeaderText = "Giáo viên";
            GiaoVien.MinimumWidth = 8;
            GiaoVien.Name = "GiaoVien";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
            label1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            label1.Location = new System.Drawing.Point(474, 29);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(281, 45);
            label1.TabIndex = 171;
            label1.Text = "THỜI KHÓA BIỂU";
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new System.Drawing.Point(1105, 80);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new System.Drawing.Size(112, 34);
            btnTimKiem.TabIndex = 195;
            btnTimKiem.Text = "Tìm Kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // btnLuu
            // 
            btnLuu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnLuu.Location = new System.Drawing.Point(764, 565);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new System.Drawing.Size(126, 45);
            btnLuu.TabIndex = 196;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnXuatExcel.Location = new System.Drawing.Point(764, 693);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new System.Drawing.Size(126, 45);
            btnXuatExcel.TabIndex = 223;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click_1;
            // 
            // btnNhapExcel
            // 
            btnNhapExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnNhapExcel.Location = new System.Drawing.Point(616, 694);
            btnNhapExcel.Name = "btnNhapExcel";
            btnNhapExcel.Size = new System.Drawing.Size(126, 45);
            btnNhapExcel.TabIndex = 222;
            btnNhapExcel.Text = "Nhập Excel";
            btnNhapExcel.UseVisualStyleBackColor = true;
            btnNhapExcel.Click += btnNhapExcel_Click;
            // 
            // cboGiaoVien
            // 
            cboGiaoVien.FormattingEnabled = true;
            cboGiaoVien.Location = new System.Drawing.Point(276, 717);
            cboGiaoVien.Name = "cboGiaoVien";
            cboGiaoVien.Size = new System.Drawing.Size(250, 33);
            cboGiaoVien.TabIndex = 224;
            // 
            // cboLop
            // 
            cboLop.FormattingEnabled = true;
            cboLop.Location = new System.Drawing.Point(276, 600);
            cboLop.Name = "cboLop";
            cboLop.Size = new System.Drawing.Size(250, 33);
            cboLop.TabIndex = 225;
            // 
            // frmTKB
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1229, 785);
            Controls.Add(cboLop);
            Controls.Add(cboGiaoVien);
            Controls.Add(btnXuatExcel);
            Controls.Add(btnNhapExcel);
            Controls.Add(btnLuu);
            Controls.Add(btnTimKiem);
            Controls.Add(txtThu);
            Controls.Add(cboMonHoc);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtTimKiem);
            Controls.Add(txtTiet);
            Controls.Add(btnSua);
            Controls.Add(btnThoat);
            Controls.Add(btnTaiLai);
            Controls.Add(btnHuy);
            Controls.Add(btnXoa);
            Controls.Add(btnThem);
            Controls.Add(cboDSLop);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Name = "frmTKB";
            Text = "frmTKB";
            Load += frmTKB_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.TextBox txtThu;
        private System.Windows.Forms.ComboBox cboMonHoc;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.TextBox txtTiet;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnTaiLai;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.ComboBox cboDSLop;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.DataGridViewTextBoxColumn Thu;
        private System.Windows.Forms.DataGridViewTextBoxColumn Lop;
        private System.Windows.Forms.DataGridViewTextBoxColumn MonHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn GiaoVien;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Button btnNhapExcel;
        private System.Windows.Forms.ComboBox cboGiaoVien;
        private System.Windows.Forms.ComboBox cboLop;
    }
}