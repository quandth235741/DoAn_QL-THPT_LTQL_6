namespace QuanLyDiemTHPT
{
    partial class frmQuanLyGiaoVien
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
            btnTimKiem = new System.Windows.Forms.Button();
            txtTenGV = new System.Windows.Forms.TextBox();
            txtMAGV = new System.Windows.Forms.TextBox();
            cboMonHoc = new System.Windows.Forms.ComboBox();
            label9 = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            txtTimKiem = new System.Windows.Forms.TextBox();
            txtSDT = new System.Windows.Forms.TextBox();
            btnSua = new System.Windows.Forms.Button();
            btnThoat = new System.Windows.Forms.Button();
            btnTaiLai = new System.Windows.Forms.Button();
            btnHuy = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            btnThem = new System.Windows.Forms.Button();
            cboChuyenMon = new System.Windows.Forms.ComboBox();
            label2 = new System.Windows.Forms.Label();
            dataGridView1 = new System.Windows.Forms.DataGridView();
            ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            MaGiaoVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            SDT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ChuyenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            LopChuNhiem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            label1 = new System.Windows.Forms.Label();
            cboLopCN = new System.Windows.Forms.ComboBox();
            btnLuu = new System.Windows.Forms.Button();
            btnNhapExcel = new System.Windows.Forms.Button();
            btnXuatExcel = new System.Windows.Forms.Button();
            label3 = new System.Windows.Forms.Label();
            txtEmail = new System.Windows.Forms.TextBox();
            btnXemTKB = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new System.Drawing.Point(1132, 60);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new System.Drawing.Size(112, 34);
            btnTimKiem.TabIndex = 217;
            btnTimKiem.Text = "Tìm Kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // txtTenGV
            // 
            txtTenGV.Location = new System.Drawing.Point(104, 598);
            txtTenGV.Name = "txtTenGV";
            txtTenGV.Size = new System.Drawing.Size(188, 31);
            txtTenGV.TabIndex = 214;
            // 
            // txtMAGV
            // 
            txtMAGV.Location = new System.Drawing.Point(104, 558);
            txtMAGV.Name = "txtMAGV";
            txtMAGV.Size = new System.Drawing.Size(188, 31);
            txtMAGV.TabIndex = 213;
            // 
            // cboMonHoc
            // 
            cboMonHoc.FormattingEnabled = true;
            cboMonHoc.Location = new System.Drawing.Point(458, 557);
            cboMonHoc.Name = "cboMonHoc";
            cboMonHoc.Size = new System.Drawing.Size(188, 33);
            cboMonHoc.TabIndex = 212;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new System.Drawing.Point(378, 601);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(75, 25);
            label9.TabIndex = 211;
            label9.Text = "Lớp CN:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(51, 643);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(47, 25);
            label8.TabIndex = 210;
            label8.Text = "SDT:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new System.Drawing.Point(28, 601);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(70, 25);
            label7.TabIndex = 209;
            label7.Text = "Tên GV:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(29, 561);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(69, 25);
            label6.TabIndex = 208;
            label6.Text = "Mã GV:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(336, 561);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(117, 25);
            label5.TabIndex = 207;
            label5.Text = "Chuyên Môn:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new System.Drawing.Point(901, 61);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new System.Drawing.Size(220, 31);
            txtTimKiem.TabIndex = 206;
            // 
            // txtSDT
            // 
            txtSDT.Location = new System.Drawing.Point(104, 640);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new System.Drawing.Size(188, 31);
            txtSDT.TabIndex = 215;
            // 
            // btnSua
            // 
            btnSua.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnSua.Location = new System.Drawing.Point(949, 548);
            btnSua.Name = "btnSua";
            btnSua.Size = new System.Drawing.Size(126, 40);
            btnSua.TabIndex = 205;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnThoat.Location = new System.Drawing.Point(1078, 593);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new System.Drawing.Size(126, 40);
            btnThoat.TabIndex = 204;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnTaiLai
            // 
            btnTaiLai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnTaiLai.Location = new System.Drawing.Point(820, 593);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new System.Drawing.Size(126, 40);
            btnTaiLai.TabIndex = 203;
            btnTaiLai.Text = "Tải lại";
            btnTaiLai.UseVisualStyleBackColor = true;
            btnTaiLai.Click += btnTaiLai_Click;
            // 
            // btnHuy
            // 
            btnHuy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnHuy.Location = new System.Drawing.Point(691, 593);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new System.Drawing.Size(126, 40);
            btnHuy.TabIndex = 202;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnXoa.Location = new System.Drawing.Point(1078, 548);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new System.Drawing.Size(126, 40);
            btnXoa.TabIndex = 201;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnThem.Location = new System.Drawing.Point(691, 548);
            btnThem.Name = "btnThem";
            btnThem.Size = new System.Drawing.Size(126, 40);
            btnThem.TabIndex = 200;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // cboChuyenMon
            // 
            cboChuyenMon.FormattingEnabled = true;
            cboChuyenMon.Location = new System.Drawing.Point(129, 62);
            cboChuyenMon.Name = "cboChuyenMon";
            cboChuyenMon.Size = new System.Drawing.Size(200, 33);
            cboChuyenMon.TabIndex = 199;
            cboChuyenMon.SelectedIndexChanged += cboChuyenMon_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = System.Drawing.Color.Transparent;
            label2.Location = new System.Drawing.Point(14, 65);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(117, 25);
            label2.TabIndex = 198;
            label2.Text = "Chuyên môn:";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { ID, MaGiaoVien, HoTen, SDT, Email, ChuyenMon, LopChuNhiem });
            dataGridView1.Location = new System.Drawing.Point(11, 99);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new System.Drawing.Size(1234, 434);
            dataGridView1.TabIndex = 197;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.MinimumWidth = 8;
            ID.Name = "ID";
            ID.Visible = false;
            // 
            // MaGiaoVien
            // 
            MaGiaoVien.DataPropertyName = "MaGiaoVien";
            MaGiaoVien.HeaderText = "Mã giáo viên";
            MaGiaoVien.MinimumWidth = 8;
            MaGiaoVien.Name = "MaGiaoVien";
            // 
            // HoTen
            // 
            HoTen.DataPropertyName = "HoTen";
            HoTen.HeaderText = "Họ và tên";
            HoTen.MinimumWidth = 8;
            HoTen.Name = "HoTen";
            // 
            // SDT
            // 
            SDT.DataPropertyName = "SDT";
            SDT.HeaderText = "Số điện thoại";
            SDT.MinimumWidth = 8;
            SDT.Name = "SDT";
            // 
            // Email
            // 
            Email.DataPropertyName = "Email";
            Email.HeaderText = "Email";
            Email.MinimumWidth = 8;
            Email.Name = "Email";
            // 
            // ChuyenMon
            // 
            ChuyenMon.DataPropertyName = "ChuyenMon";
            ChuyenMon.HeaderText = "Chuyên môn";
            ChuyenMon.MinimumWidth = 8;
            ChuyenMon.Name = "ChuyenMon";
            // 
            // LopChuNhiem
            // 
            LopChuNhiem.DataPropertyName = "LopChuNhiem";
            LopChuNhiem.HeaderText = "Lớp chủ nhiệm";
            LopChuNhiem.MinimumWidth = 8;
            LopChuNhiem.Name = "LopChuNhiem";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
            label1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            label1.Location = new System.Drawing.Point(464, 22);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(328, 45);
            label1.TabIndex = 196;
            label1.Text = "QUẢN LÝ GIÁO VIÊN";
            // 
            // cboLopCN
            // 
            cboLopCN.FormattingEnabled = true;
            cboLopCN.Location = new System.Drawing.Point(458, 597);
            cboLopCN.Name = "cboLopCN";
            cboLopCN.Size = new System.Drawing.Size(188, 33);
            cboLopCN.TabIndex = 218;
            // 
            // btnLuu
            // 
            btnLuu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnLuu.Location = new System.Drawing.Point(820, 548);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new System.Drawing.Size(126, 40);
            btnLuu.TabIndex = 219;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnNhapExcel
            // 
            btnNhapExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnNhapExcel.Location = new System.Drawing.Point(691, 639);
            btnNhapExcel.Name = "btnNhapExcel";
            btnNhapExcel.Size = new System.Drawing.Size(255, 40);
            btnNhapExcel.TabIndex = 220;
            btnNhapExcel.Text = "Nhập Excel";
            btnNhapExcel.UseVisualStyleBackColor = true;
            btnNhapExcel.Click += btnNhapExcel_Click_1;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnXuatExcel.Location = new System.Drawing.Point(949, 639);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new System.Drawing.Size(255, 40);
            btnXuatExcel.TabIndex = 221;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(395, 643);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(58, 25);
            label3.TabIndex = 222;
            label3.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new System.Drawing.Point(458, 640);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new System.Drawing.Size(188, 31);
            txtEmail.TabIndex = 223;
            // 
            // btnXemTKB
            // 
            btnXemTKB.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnXemTKB.Location = new System.Drawing.Point(949, 593);
            btnXemTKB.Name = "btnXemTKB";
            btnXemTKB.Size = new System.Drawing.Size(126, 40);
            btnXemTKB.TabIndex = 224;
            btnXemTKB.Text = "Xem TKB";
            btnXemTKB.UseVisualStyleBackColor = true;
            // 
            // frmQuanLyGiaoVien
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1257, 716);
            Controls.Add(btnXemTKB);
            Controls.Add(label3);
            Controls.Add(txtEmail);
            Controls.Add(btnXuatExcel);
            Controls.Add(btnNhapExcel);
            Controls.Add(btnLuu);
            Controls.Add(cboLopCN);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTenGV);
            Controls.Add(txtMAGV);
            Controls.Add(cboMonHoc);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtTimKiem);
            Controls.Add(txtSDT);
            Controls.Add(btnSua);
            Controls.Add(btnThoat);
            Controls.Add(btnTaiLai);
            Controls.Add(btnHuy);
            Controls.Add(btnXoa);
            Controls.Add(btnThem);
            Controls.Add(cboChuyenMon);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Name = "frmQuanLyGiaoVien";
            Text = "frmQuanLyGiaoVien";
            Load += frmQuanLyGiaoVien_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.TextBox txtTenGV;
        private System.Windows.Forms.TextBox txtMAGV;
        private System.Windows.Forms.ComboBox cboMonHoc;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnTaiLai;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.ComboBox cboChuyenMon;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboLopCN;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaGiaoVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn SDT;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn ChuyenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn LopChuNhiem;
        private System.Windows.Forms.Button btnNhapExcel;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnXemTKB;
    }
}