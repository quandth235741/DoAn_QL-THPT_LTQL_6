namespace QuanLyDiemTHPT
{
    partial class frmLSHD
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            label4 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            btnTimKiem = new System.Windows.Forms.Button();
            txtTimKiem = new System.Windows.Forms.TextBox();
            btnThoat = new System.Windows.Forms.Button();
            cboDoiTuong = new System.Windows.Forms.ComboBox();
            label2 = new System.Windows.Forms.Label();
            dataGridView1 = new System.Windows.Forms.DataGridView();
            label1 = new System.Windows.Forms.Label();
            ThoiGian = new System.Windows.Forms.DataGridViewTextBoxColumn();
            TenNguoiDung = new System.Windows.Forms.DataGridViewTextBoxColumn();
            HanhDong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            DoiTuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            NoiDungChiTiet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(280, 118);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(92, 25);
            label4.TabIndex = 232;
            label4.Text = "Đến ngày:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(57, 118);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(80, 25);
            label3.TabIndex = 231;
            label3.Text = "Từ ngày:";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new System.Drawing.Point(380, 115);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new System.Drawing.Size(127, 31);
            dtpDenNgay.TabIndex = 230;
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new System.Drawing.Point(145, 115);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new System.Drawing.Size(127, 31);
            dtpTuNgay.TabIndex = 229;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new System.Drawing.Point(1002, 113);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new System.Drawing.Size(97, 34);
            btnTimKiem.TabIndex = 228;
            btnTimKiem.Text = "Tìm Kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new System.Drawing.Point(776, 115);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new System.Drawing.Size(220, 31);
            txtTimKiem.TabIndex = 227;
            // 
            // btnThoat
            // 
            btnThoat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnThoat.Location = new System.Drawing.Point(517, 532);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new System.Drawing.Size(126, 48);
            btnThoat.TabIndex = 226;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // cboDoiTuong
            // 
            cboDoiTuong.FormattingEnabled = true;
            cboDoiTuong.Location = new System.Drawing.Point(633, 114);
            cboDoiTuong.Name = "cboDoiTuong";
            cboDoiTuong.Size = new System.Drawing.Size(126, 33);
            cboDoiTuong.TabIndex = 225;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = System.Drawing.Color.Transparent;
            label2.Location = new System.Drawing.Point(533, 118);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(98, 25);
            label2.TabIndex = 224;
            label2.Text = "Đối tượng:";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { ThoiGian, TenNguoiDung, HanhDong, DoiTuong, NoiDungChiTiet });
            dataGridView1.Location = new System.Drawing.Point(61, 153);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new System.Drawing.Size(1038, 357);
            dataGridView1.TabIndex = 223;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
            label1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            label1.Location = new System.Drawing.Point(404, 19);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(348, 45);
            label1.TabIndex = 222;
            label1.Text = "LỊCH SỬ HOẠT ĐỘNG";
            // 
            // ThoiGian
            // 
            ThoiGian.DataPropertyName = "ThoiGian";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "G";
            dataGridViewCellStyle3.NullValue = null;
            ThoiGian.DefaultCellStyle = dataGridViewCellStyle3;
            ThoiGian.HeaderText = "Thời gian";
            ThoiGian.MinimumWidth = 8;
            ThoiGian.Name = "ThoiGian";
            ThoiGian.ReadOnly = true;
            // 
            // TenNguoiDung
            // 
            TenNguoiDung.DataPropertyName = "TenNguoiDung";
            TenNguoiDung.HeaderText = "Tài khoản";
            TenNguoiDung.MinimumWidth = 8;
            TenNguoiDung.Name = "TenNguoiDung";
            TenNguoiDung.ReadOnly = true;
            // 
            // HanhDong
            // 
            HanhDong.DataPropertyName = "HanhDong";
            HanhDong.HeaderText = "Hành động";
            HanhDong.MinimumWidth = 8;
            HanhDong.Name = "HanhDong";
            HanhDong.ReadOnly = true;
            // 
            // DoiTuong
            // 
            DoiTuong.DataPropertyName = "DoiTuong";
            DoiTuong.HeaderText = "Đối tượng";
            DoiTuong.MinimumWidth = 8;
            DoiTuong.Name = "DoiTuong";
            DoiTuong.ReadOnly = true;
            // 
            // NoiDungChiTiet
            // 
            NoiDungChiTiet.DataPropertyName = "NoiDungChiTiet";
            NoiDungChiTiet.HeaderText = "Nội dung chi tiết";
            NoiDungChiTiet.MinimumWidth = 8;
            NoiDungChiTiet.Name = "NoiDungChiTiet";
            NoiDungChiTiet.ReadOnly = true;
            // 
            // frmLSHD
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1157, 637);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dtpDenNgay);
            Controls.Add(dtpTuNgay);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnThoat);
            Controls.Add(cboDoiTuong);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Name = "frmLSHD";
            Text = "frmLSHD";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.ComboBox cboDoiTuong;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThoiGian;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenNguoiDung;
        private System.Windows.Forms.DataGridViewTextBoxColumn HanhDong;
        private System.Windows.Forms.DataGridViewTextBoxColumn DoiTuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn NoiDungChiTiet;
    }
}