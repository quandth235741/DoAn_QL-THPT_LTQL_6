namespace QuanLyDiemTHPT
{
    partial class frmBangDiemChiTiet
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
            label1 = new System.Windows.Forms.Label();
            dgvBangDiem = new System.Windows.Forms.DataGridView();
            TenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            DiemMieng = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Diem15p = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Diem45p = new System.Windows.Forms.DataGridViewTextBoxColumn();
            DiemCuoiKy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            DiemTB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            cboHocKy = new System.Windows.Forms.ComboBox();
            label3 = new System.Windows.Forms.Label();
            cboDSLop = new System.Windows.Forms.ComboBox();
            label2 = new System.Windows.Forms.Label();
            btnSua = new System.Windows.Forms.Button();
            btnThoat = new System.Windows.Forms.Button();
            btnTaiLai = new System.Windows.Forms.Button();
            btnHuy = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            btnThem = new System.Windows.Forms.Button();
            label4 = new System.Windows.Forms.Label();
            txtHoTen = new System.Windows.Forms.TextBox();
            label5 = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            label9 = new System.Windows.Forms.Label();
            cboMonHoc = new System.Windows.Forms.ComboBox();
            txtDiemMieng = new System.Windows.Forms.TextBox();
            txtKT15p = new System.Windows.Forms.TextBox();
            txtKT45p = new System.Windows.Forms.TextBox();
            txtCuoiKy = new System.Windows.Forms.TextBox();
            txtTBC = new System.Windows.Forms.TextBox();
            label10 = new System.Windows.Forms.Label();
            btnLuu = new System.Windows.Forms.Button();
            btnXuatExcel = new System.Windows.Forms.Button();
            btnNhapExcel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dgvBangDiem).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
            label1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            label1.Location = new System.Drawing.Point(493, 22);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(362, 45);
            label1.TabIndex = 1;
            label1.Text = "BẢNG ĐIỂM CÁ NHÂN";
            // 
            // dgvBangDiem
            // 
            dgvBangDiem.AllowUserToAddRows = false;
            dgvBangDiem.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvBangDiem.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            dgvBangDiem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBangDiem.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { TenMon, DiemMieng, Diem15p, Diem45p, DiemCuoiKy, DiemTB });
            dgvBangDiem.Location = new System.Drawing.Point(57, 121);
            dgvBangDiem.Name = "dgvBangDiem";
            dgvBangDiem.RowHeadersWidth = 62;
            dgvBangDiem.Size = new System.Drawing.Size(1234, 434);
            dgvBangDiem.TabIndex = 2;
            // 
            // TenMon
            // 
            TenMon.DataPropertyName = "TenMon";
            TenMon.HeaderText = "Môn học";
            TenMon.MinimumWidth = 8;
            TenMon.Name = "TenMon";
            // 
            // DiemMieng
            // 
            DiemMieng.DataPropertyName = "DiemMieng";
            DiemMieng.HeaderText = "Điểm miệng";
            DiemMieng.MinimumWidth = 8;
            DiemMieng.Name = "DiemMieng";
            // 
            // Diem15p
            // 
            Diem15p.DataPropertyName = "Diem15p";
            Diem15p.HeaderText = "KT 15p";
            Diem15p.MinimumWidth = 8;
            Diem15p.Name = "Diem15p";
            // 
            // Diem45p
            // 
            Diem45p.DataPropertyName = "Diem45p";
            Diem45p.HeaderText = "KT 45p";
            Diem45p.MinimumWidth = 8;
            Diem45p.Name = "Diem45p";
            // 
            // DiemCuoiKy
            // 
            DiemCuoiKy.DataPropertyName = "DiemCuoiKy";
            DiemCuoiKy.HeaderText = "Cuối kỳ";
            DiemCuoiKy.MinimumWidth = 8;
            DiemCuoiKy.Name = "DiemCuoiKy";
            // 
            // DiemTB
            // 
            DiemTB.DataPropertyName = "DiemTB";
            DiemTB.HeaderText = "Trung bình cộng";
            DiemTB.MinimumWidth = 8;
            DiemTB.Name = "DiemTB";
            // 
            // cboHocKy
            // 
            cboHocKy.FormattingEnabled = true;
            cboHocKy.Location = new System.Drawing.Point(363, 84);
            cboHocKy.Name = "cboHocKy";
            cboHocKy.Size = new System.Drawing.Size(120, 33);
            cboHocKy.TabIndex = 8;
            cboHocKy.SelectedIndexChanged += cboHocKy_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = System.Drawing.Color.Transparent;
            label3.Location = new System.Drawing.Point(292, 88);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(71, 25);
            label3.TabIndex = 7;
            label3.Text = "Học kỳ:";
            // 
            // cboDSLop
            // 
            cboDSLop.FormattingEnabled = true;
            cboDSLop.Location = new System.Drawing.Point(144, 84);
            cboDSLop.Name = "cboDSLop";
            cboDSLop.Size = new System.Drawing.Size(120, 33);
            cboDSLop.TabIndex = 6;
            cboDSLop.SelectedIndexChanged += cboDSLop_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = System.Drawing.Color.Transparent;
            label2.Location = new System.Drawing.Point(55, 87);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(89, 25);
            label2.TabIndex = 5;
            label2.Text = "Chọn lớp:";
            // 
            // btnSua
            // 
            btnSua.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnSua.Location = new System.Drawing.Point(611, 641);
            btnSua.Name = "btnSua";
            btnSua.Size = new System.Drawing.Size(126, 48);
            btnSua.TabIndex = 156;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnThoat.Location = new System.Drawing.Point(1133, 641);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new System.Drawing.Size(126, 48);
            btnThoat.TabIndex = 154;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnTaiLai
            // 
            btnTaiLai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnTaiLai.Location = new System.Drawing.Point(959, 641);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new System.Drawing.Size(126, 48);
            btnTaiLai.TabIndex = 153;
            btnTaiLai.Text = "Tải lại";
            btnTaiLai.UseVisualStyleBackColor = true;
            btnTaiLai.Click += btnTaiLai_Click;
            // 
            // btnHuy
            // 
            btnHuy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnHuy.Location = new System.Drawing.Point(785, 641);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new System.Drawing.Size(126, 48);
            btnHuy.TabIndex = 152;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnXoa.Location = new System.Drawing.Point(437, 641);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new System.Drawing.Size(126, 48);
            btnXoa.TabIndex = 151;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnThem.Location = new System.Drawing.Point(89, 641);
            btnThem.Name = "btnThem";
            btnThem.Size = new System.Drawing.Size(126, 48);
            btnThem.TabIndex = 150;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(992, 90);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(93, 25);
            label4.TabIndex = 157;
            label4.Text = "Họ và tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new System.Drawing.Point(1091, 87);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new System.Drawing.Size(200, 31);
            txtHoTen.TabIndex = 159;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(52, 569);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(87, 25);
            label5.TabIndex = 160;
            label5.Text = "Môn học:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(301, 569);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(113, 25);
            label6.TabIndex = 161;
            label6.Text = "Điểm miệng:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new System.Drawing.Point(539, 569);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(71, 25);
            label7.TabIndex = 162;
            label7.Text = "KT 15p:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(740, 569);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(71, 25);
            label8.TabIndex = 163;
            label8.Text = "KT 45p:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new System.Drawing.Point(935, 569);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(75, 25);
            label9.TabIndex = 164;
            label9.Text = "Cuối kỳ:";
            // 
            // cboMonHoc
            // 
            cboMonHoc.FormattingEnabled = true;
            cboMonHoc.Location = new System.Drawing.Point(139, 565);
            cboMonHoc.Name = "cboMonHoc";
            cboMonHoc.Size = new System.Drawing.Size(142, 33);
            cboMonHoc.TabIndex = 165;
            // 
            // txtDiemMieng
            // 
            txtDiemMieng.Location = new System.Drawing.Point(412, 566);
            txtDiemMieng.Name = "txtDiemMieng";
            txtDiemMieng.Size = new System.Drawing.Size(107, 31);
            txtDiemMieng.TabIndex = 167;
            // 
            // txtKT15p
            // 
            txtKT15p.Location = new System.Drawing.Point(611, 566);
            txtKT15p.Name = "txtKT15p";
            txtKT15p.Size = new System.Drawing.Size(107, 31);
            txtKT15p.TabIndex = 168;
            // 
            // txtKT45p
            // 
            txtKT45p.Location = new System.Drawing.Point(810, 566);
            txtKT45p.Name = "txtKT45p";
            txtKT45p.Size = new System.Drawing.Size(107, 31);
            txtKT45p.TabIndex = 169;
            // 
            // txtCuoiKy
            // 
            txtCuoiKy.Location = new System.Drawing.Point(1009, 566);
            txtCuoiKy.Name = "txtCuoiKy";
            txtCuoiKy.Size = new System.Drawing.Size(107, 31);
            txtCuoiKy.TabIndex = 170;
            // 
            // txtTBC
            // 
            txtTBC.Location = new System.Drawing.Point(1182, 566);
            txtTBC.Name = "txtTBC";
            txtTBC.Size = new System.Drawing.Size(107, 31);
            txtTBC.TabIndex = 172;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new System.Drawing.Point(1133, 569);
            label10.Name = "label10";
            label10.Size = new System.Drawing.Size(46, 25);
            label10.TabIndex = 171;
            label10.Text = "TBC:";
            // 
            // btnLuu
            // 
            btnLuu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnLuu.Location = new System.Drawing.Point(263, 641);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new System.Drawing.Size(126, 48);
            btnLuu.TabIndex = 198;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnXuatExcel.Location = new System.Drawing.Point(707, 698);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new System.Drawing.Size(126, 48);
            btnXuatExcel.TabIndex = 200;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            // 
            // btnNhapExcel
            // 
            btnNhapExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnNhapExcel.Location = new System.Drawing.Point(515, 698);
            btnNhapExcel.Name = "btnNhapExcel";
            btnNhapExcel.Size = new System.Drawing.Size(126, 48);
            btnNhapExcel.TabIndex = 199;
            btnNhapExcel.Text = "Nhập excel";
            btnNhapExcel.UseVisualStyleBackColor = true;
            // 
            // frmBangDiemChiTiet
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.Gainsboro;
            ClientSize = new System.Drawing.Size(1349, 758);
            Controls.Add(btnXuatExcel);
            Controls.Add(btnNhapExcel);
            Controls.Add(btnLuu);
            Controls.Add(txtTBC);
            Controls.Add(label10);
            Controls.Add(txtCuoiKy);
            Controls.Add(txtKT45p);
            Controls.Add(txtKT15p);
            Controls.Add(txtDiemMieng);
            Controls.Add(cboMonHoc);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtHoTen);
            Controls.Add(label4);
            Controls.Add(btnSua);
            Controls.Add(btnThoat);
            Controls.Add(btnTaiLai);
            Controls.Add(btnHuy);
            Controls.Add(btnXoa);
            Controls.Add(btnThem);
            Controls.Add(cboHocKy);
            Controls.Add(label3);
            Controls.Add(cboDSLop);
            Controls.Add(label2);
            Controls.Add(dgvBangDiem);
            Controls.Add(label1);
            Name = "frmBangDiemChiTiet";
            Text = "frmBangDiemChiTiet";
            Load += frmBangDiemChiTiet_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBangDiem).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvBangDiem;
        private System.Windows.Forms.ComboBox cboHocKy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboDSLop;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnTaiLai;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cboMonHoc;
        private System.Windows.Forms.TextBox txtDiemMieng;
        private System.Windows.Forms.TextBox txtKT15p;
        private System.Windows.Forms.TextBox txtKT45p;
        private System.Windows.Forms.TextBox txtCuoiKy;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiemMieng;
        private System.Windows.Forms.DataGridViewTextBoxColumn Diem15p;
        private System.Windows.Forms.DataGridViewTextBoxColumn Diem45p;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiemCuoiKy;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiemTB;
        private System.Windows.Forms.TextBox txtTBC;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Button btnNhapExcel;
    }
}