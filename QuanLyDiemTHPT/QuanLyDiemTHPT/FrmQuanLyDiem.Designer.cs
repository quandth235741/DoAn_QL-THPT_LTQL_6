namespace QuanLyDiemTHPT
{
    partial class FrmQuanLyDiem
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
            label2 = new System.Windows.Forms.Label();
            cboDSLop = new System.Windows.Forms.ComboBox();
            cboHocKy = new System.Windows.Forms.ComboBox();
            label3 = new System.Windows.Forms.Label();
            txtTimKiem = new System.Windows.Forms.TextBox();
            btnTimKiem = new System.Windows.Forms.Button();
            dataGridView1 = new System.Windows.Forms.DataGridView();
            label4 = new System.Windows.Forms.Label();
            txtThongkKe = new System.Windows.Forms.TextBox();
            btnBangDiemChiTiet = new System.Windows.Forms.Button();
            btnBackHome = new System.Windows.Forms.Button();
            panel1 = new System.Windows.Forms.Panel();
            HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            TenLop = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Toan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            VatLy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Hoa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            SinhHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            LichSu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            DiaLy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            TiengAnh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            GDCD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            TinHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            NguVan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            DiemTBChung = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
            label1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            label1.Location = new System.Drawing.Point(527, 20);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(248, 45);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ ĐIỂM";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = System.Drawing.Color.Gainsboro;
            label2.Location = new System.Drawing.Point(96, 133);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(89, 25);
            label2.TabIndex = 1;
            label2.Text = "Chọn lớp:";
            // 
            // cboDSLop
            // 
            cboDSLop.FormattingEnabled = true;
            cboDSLop.Location = new System.Drawing.Point(184, 131);
            cboDSLop.Name = "cboDSLop";
            cboDSLop.Size = new System.Drawing.Size(120, 33);
            cboDSLop.TabIndex = 2;
            cboDSLop.SelectedIndexChanged += cboDSLop_SelectedIndexChanged;
            // 
            // cboHocKy
            // 
            cboHocKy.FormattingEnabled = true;
            cboHocKy.Location = new System.Drawing.Point(405, 131);
            cboHocKy.Name = "cboHocKy";
            cboHocKy.Size = new System.Drawing.Size(120, 33);
            cboHocKy.TabIndex = 4;
            cboHocKy.SelectedIndexChanged += cboHocKy_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = System.Drawing.Color.Gainsboro;
            label3.Location = new System.Drawing.Point(333, 134);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(71, 25);
            label3.TabIndex = 3;
            label3.Text = "Học kỳ:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new System.Drawing.Point(894, 134);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new System.Drawing.Size(195, 31);
            txtTimKiem.TabIndex = 5;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new System.Drawing.Point(1093, 132);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new System.Drawing.Size(112, 34);
            btnTimKiem.TabIndex = 6;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { HoTen, TenLop, Toan, VatLy, Hoa, SinhHoc, LichSu, DiaLy, TiengAnh, GDCD, TinHoc, NguVan, DiemTBChung });
            dataGridView1.Location = new System.Drawing.Point(102, 170);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new System.Drawing.Size(1103, 317);
            dataGridView1.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = System.Drawing.Color.Gainsboro;
            label4.Location = new System.Drawing.Point(68, 415);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(168, 25);
            label4.TabIndex = 8;
            label4.Text = "Thông tin thống kê:";
            // 
            // txtThongkKe
            // 
            txtThongkKe.Location = new System.Drawing.Point(245, 413);
            txtThongkKe.Name = "txtThongkKe";
            txtThongkKe.Size = new System.Drawing.Size(929, 31);
            txtThongkKe.TabIndex = 9;
            // 
            // btnBangDiemChiTiet
            // 
            btnBangDiemChiTiet.Location = new System.Drawing.Point(423, 551);
            btnBangDiemChiTiet.Name = "btnBangDiemChiTiet";
            btnBangDiemChiTiet.Size = new System.Drawing.Size(198, 43);
            btnBangDiemChiTiet.TabIndex = 10;
            btnBangDiemChiTiet.Text = "Bảng điểm chi tiết";
            btnBangDiemChiTiet.UseVisualStyleBackColor = true;
            // 
            // btnBackHome
            // 
            btnBackHome.Location = new System.Drawing.Point(683, 551);
            btnBackHome.Name = "btnBackHome";
            btnBackHome.Size = new System.Drawing.Size(198, 43);
            btnBackHome.TabIndex = 11;
            btnBackHome.Text = "Quay lại trang chủ";
            btnBackHome.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.BackColor = System.Drawing.Color.Gainsboro;
            panel1.Controls.Add(txtThongkKe);
            panel1.Controls.Add(label4);
            panel1.Location = new System.Drawing.Point(32, 85);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(1239, 530);
            panel1.TabIndex = 12;
            // 
            // HoTen
            // 
            HoTen.DataPropertyName = "HoTen";
            HoTen.HeaderText = "Họ Tên";
            HoTen.MinimumWidth = 8;
            HoTen.Name = "HoTen";
            // 
            // TenLop
            // 
            TenLop.DataPropertyName = "TenLop";
            TenLop.HeaderText = "Lớp";
            TenLop.MinimumWidth = 8;
            TenLop.Name = "TenLop";
            // 
            // Toan
            // 
            Toan.DataPropertyName = "Toan";
            Toan.HeaderText = "Toán";
            Toan.MinimumWidth = 8;
            Toan.Name = "Toan";
            // 
            // VatLy
            // 
            VatLy.DataPropertyName = "VatLy";
            VatLy.HeaderText = "Vật lý";
            VatLy.MinimumWidth = 8;
            VatLy.Name = "VatLy";
            // 
            // Hoa
            // 
            Hoa.DataPropertyName = "Hoa";
            Hoa.HeaderText = "Hóa";
            Hoa.MinimumWidth = 8;
            Hoa.Name = "Hoa";
            // 
            // SinhHoc
            // 
            SinhHoc.DataPropertyName = "SinhHoc";
            SinhHoc.HeaderText = "Sinh Học";
            SinhHoc.MinimumWidth = 8;
            SinhHoc.Name = "SinhHoc";
            // 
            // LichSu
            // 
            LichSu.DataPropertyName = "LichSu";
            LichSu.HeaderText = "Lịch Sử";
            LichSu.MinimumWidth = 8;
            LichSu.Name = "LichSu";
            // 
            // DiaLy
            // 
            DiaLy.DataPropertyName = "DiaLy";
            DiaLy.HeaderText = "Địa Lý";
            DiaLy.MinimumWidth = 8;
            DiaLy.Name = "DiaLy";
            // 
            // TiengAnh
            // 
            TiengAnh.DataPropertyName = "TiengAnh";
            TiengAnh.HeaderText = "Tiếng Anh";
            TiengAnh.MinimumWidth = 8;
            TiengAnh.Name = "TiengAnh";
            // 
            // GDCD
            // 
            GDCD.DataPropertyName = "GDCD";
            GDCD.HeaderText = "GDCD";
            GDCD.MinimumWidth = 8;
            GDCD.Name = "GDCD";
            // 
            // TinHoc
            // 
            TinHoc.DataPropertyName = "TinHoc";
            TinHoc.HeaderText = "Tin Học";
            TinHoc.MinimumWidth = 8;
            TinHoc.Name = "TinHoc";
            // 
            // NguVan
            // 
            NguVan.DataPropertyName = "NguVan";
            NguVan.HeaderText = "Ngữ Văn";
            NguVan.MinimumWidth = 8;
            NguVan.Name = "NguVan";
            // 
            // DiemTBChung
            // 
            DiemTBChung.DataPropertyName = "DiemTBChung";
            DiemTBChung.HeaderText = "Điểm Trung Bình";
            DiemTBChung.MinimumWidth = 8;
            DiemTBChung.Name = "DiemTBChung";
            // 
            // FrmQuanLyDiem
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.Silver;
            ClientSize = new System.Drawing.Size(1303, 687);
            Controls.Add(btnBackHome);
            Controls.Add(btnBangDiemChiTiet);
            Controls.Add(dataGridView1);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(cboHocKy);
            Controls.Add(label3);
            Controls.Add(cboDSLop);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "FrmQuanLyDiem";
            Text = "FrmQuanLyDiem";
            Load += FrmQuanLyDiem_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboDSLop;
        private System.Windows.Forms.ComboBox cboHocKy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtThongkKe;
        private System.Windows.Forms.Button btnBangDiemChiTiet;
        private System.Windows.Forms.Button btnBackHome;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenLop;
        private System.Windows.Forms.DataGridViewTextBoxColumn Toan;
        private System.Windows.Forms.DataGridViewTextBoxColumn VatLy;
        private System.Windows.Forms.DataGridViewTextBoxColumn Hoa;
        private System.Windows.Forms.DataGridViewTextBoxColumn SinhHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn LichSu;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiaLy;
        private System.Windows.Forms.DataGridViewTextBoxColumn TiengAnh;
        private System.Windows.Forms.DataGridViewTextBoxColumn GDCD;
        private System.Windows.Forms.DataGridViewTextBoxColumn TinHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn NguVan;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiemTBChung;
    }
}