namespace Bài_Kiểm_Tra_Thực_Hành
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private System.Windows.Forms.ComboBox cboPhongban;
        private System.Windows.Forms.TextBox txtNhanvien;
        private System.Windows.Forms.TextBox txtLuong;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;

        private void InitializeComponent()
        {
            cboPhongban = new ComboBox();
            txtNhanvien = new TextBox();
            txtLuong = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lblSoSanh = new Label();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            dgvNhanVien = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();
            // 
            // cboPhongban
            // 
            cboPhongban.BackColor = Color.White;
            cboPhongban.ForeColor = Color.FromArgb(64, 64, 64);
            cboPhongban.Location = new Point(120, 25);
            cboPhongban.Name = "cboPhongban";
            cboPhongban.Size = new Size(232, 28);
            cboPhongban.TabIndex = 0;
            cboPhongban.SelectedIndexChanged += cboPhongban_SelectedIndexChanged;
            // 
            // txtNhanvien
            // 
            txtNhanvien.Location = new Point(120, 65);
            txtNhanvien.Name = "txtNhanvien";
            txtNhanvien.Size = new Size(232, 27);
            txtNhanvien.TabIndex = 1;
            // 
            // txtLuong
            // 
            txtLuong.Location = new Point(120, 105);
            txtLuong.Name = "txtLuong";
            txtLuong.Size = new Size(232, 27);
            txtLuong.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(30, 30);
            label1.Name = "label1";
            label1.Size = new Size(84, 20);
            label1.TabIndex = 5;
            label1.Text = "Phòng ban";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(30, 70);
            label2.Name = "label2";
            label2.Size = new Size(66, 18);
            label2.TabIndex = 6;
            label2.Text = "Tên NV";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(30, 110);
            label3.Name = "label3";
            label3.Size = new Size(54, 18);
            label3.TabIndex = 7;
            label3.Text = "Lương";
            // 
            // lblSoSanh
            // 
            lblSoSanh.AutoSize = true;
            lblSoSanh.FlatStyle = FlatStyle.Popup;
            lblSoSanh.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSoSanh.ForeColor = Color.Red;
            lblSoSanh.Location = new Point(30, 380);
            lblSoSanh.Name = "lblSoSanh";
            lblSoSanh.Size = new Size(165, 20);
            lblSoSanh.TabIndex = 4;
            lblSoSanh.Text = "Kết quả so sánh lương";
            // 
            // btnThem
            // 
            btnThem.BackColor = SystemColors.Highlight;
            btnThem.FlatStyle = FlatStyle.System;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.Location = new Point(581, 173);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 8;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = SystemColors.Highlight;
            btnSua.FlatStyle = FlatStyle.Popup;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.Location = new Point(581, 239);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 9;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Lime;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.Location = new Point(581, 302);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.BackgroundColor = SystemColors.ActiveCaption;
            dgvNhanVien.ColumnHeadersHeight = 29;
            dgvNhanVien.GridColor = SystemColors.ControlText;
            dgvNhanVien.Location = new Point(30, 150);
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.RowHeadersWidth = 51;
            dgvNhanVien.Size = new Size(510, 200);
            dgvNhanVien.TabIndex = 3;
            dgvNhanVien.CellClick += dgvNhanVien_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(882, 553);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(cboPhongban);
            Controls.Add(txtNhanvien);
            Controls.Add(txtLuong);
            Controls.Add(dgvNhanVien);
            Controls.Add(lblSoSanh);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý nhân viên theo phòng ban";
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private Label lblSoSanh;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private DataGridView dgvNhanVien;
    }
}
