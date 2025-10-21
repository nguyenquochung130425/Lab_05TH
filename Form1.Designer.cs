namespace Lab_05
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.groupBoxInfo = new System.Windows.Forms.GroupBox();
            this.labelMaSV = new System.Windows.Forms.Label();
            this.labelHoTen = new System.Windows.Forms.Label();
            this.labelKhoa = new System.Windows.Forms.Label();
            this.labelDiemTB = new System.Windows.Forms.Label();
            this.labelAnh = new System.Windows.Forms.Label();
            this.txtMaSV = new System.Windows.Forms.TextBox();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.cmbKhoa = new System.Windows.Forms.ComboBox();
            this.txtDiemTB = new System.Windows.Forms.TextBox();
            this.picAnh = new System.Windows.Forms.PictureBox();
            this.btnChonAnh = new System.Windows.Forms.Button();
            this.btnAddUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvSinhVien = new System.Windows.Forms.DataGridView();
            this.chkChuyenNganh = new System.Windows.Forms.CheckBox();
            this.groupBoxInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).BeginInit();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.Red;
            this.labelTitle.Location = new System.Drawing.Point(340, 10);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(234, 37);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Quản lý sinh viên";
            // 
            // groupBoxInfo
            // 
            this.groupBoxInfo.Controls.Add(this.labelMaSV);
            this.groupBoxInfo.Controls.Add(this.labelHoTen);
            this.groupBoxInfo.Controls.Add(this.labelKhoa);
            this.groupBoxInfo.Controls.Add(this.labelDiemTB);
            this.groupBoxInfo.Controls.Add(this.labelAnh);
            this.groupBoxInfo.Controls.Add(this.txtMaSV);
            this.groupBoxInfo.Controls.Add(this.txtHoTen);
            this.groupBoxInfo.Controls.Add(this.cmbKhoa);
            this.groupBoxInfo.Controls.Add(this.txtDiemTB);
            this.groupBoxInfo.Controls.Add(this.picAnh);
            this.groupBoxInfo.Controls.Add(this.btnChonAnh);
            this.groupBoxInfo.Controls.Add(this.btnAddUpdate);
            this.groupBoxInfo.Controls.Add(this.btnDelete);
            this.groupBoxInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.groupBoxInfo.Location = new System.Drawing.Point(20, 60);
            this.groupBoxInfo.Name = "groupBoxInfo";
            this.groupBoxInfo.Size = new System.Drawing.Size(260, 420);
            this.groupBoxInfo.TabIndex = 1;
            this.groupBoxInfo.TabStop = false;
            this.groupBoxInfo.Text = "Thông tin sinh viên";
            // 
            // labelMaSV
            // 
            this.labelMaSV.AutoSize = true;
            this.labelMaSV.Location = new System.Drawing.Point(10, 35);
            this.labelMaSV.Name = "labelMaSV";
            this.labelMaSV.Size = new System.Drawing.Size(115, 23);
            this.labelMaSV.TabIndex = 0;
            this.labelMaSV.Text = "Mã Sinh Viên:";
            // 
            // labelHoTen
            // 
            this.labelHoTen.AutoSize = true;
            this.labelHoTen.Location = new System.Drawing.Point(10, 70);
            this.labelHoTen.Name = "labelHoTen";
            this.labelHoTen.Size = new System.Drawing.Size(67, 23);
            this.labelHoTen.TabIndex = 1;
            this.labelHoTen.Text = "Họ Tên:";
            // 
            // labelKhoa
            // 
            this.labelKhoa.AutoSize = true;
            this.labelKhoa.Location = new System.Drawing.Point(10, 105);
            this.labelKhoa.Name = "labelKhoa";
            this.labelKhoa.Size = new System.Drawing.Size(53, 23);
            this.labelKhoa.TabIndex = 2;
            this.labelKhoa.Text = "Khoa:";
            // 
            // labelDiemTB
            // 
            this.labelDiemTB.AutoSize = true;
            this.labelDiemTB.Location = new System.Drawing.Point(10, 140);
            this.labelDiemTB.Name = "labelDiemTB";
            this.labelDiemTB.Size = new System.Drawing.Size(78, 23);
            this.labelDiemTB.TabIndex = 3;
            this.labelDiemTB.Text = "Điểm TB:";
            // 
            // labelAnh
            // 
            this.labelAnh.AutoSize = true;
            this.labelAnh.Location = new System.Drawing.Point(10, 180);
            this.labelAnh.Name = "labelAnh";
            this.labelAnh.Size = new System.Drawing.Size(111, 23);
            this.labelAnh.TabIndex = 4;
            this.labelAnh.Text = "Ảnh đại diện:";
            // 
            // txtMaSV
            // 
            this.txtMaSV.Location = new System.Drawing.Point(110, 32);
            this.txtMaSV.Name = "txtMaSV";
            this.txtMaSV.Size = new System.Drawing.Size(120, 30);
            this.txtMaSV.TabIndex = 5;
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(110, 67);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(120, 30);
            this.txtHoTen.TabIndex = 6;
            // 
            // cmbKhoa
            // 
            this.cmbKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKhoa.FormattingEnabled = true;
            this.cmbKhoa.Location = new System.Drawing.Point(110, 102);
            this.cmbKhoa.Name = "cmbKhoa";
            this.cmbKhoa.Size = new System.Drawing.Size(120, 31);
            this.cmbKhoa.TabIndex = 7;
            // 
            // txtDiemTB
            // 
            this.txtDiemTB.Location = new System.Drawing.Point(110, 137);
            this.txtDiemTB.Name = "txtDiemTB";
            this.txtDiemTB.Size = new System.Drawing.Size(120, 30);
            this.txtDiemTB.TabIndex = 8;
            // 
            // picAnh
            // 
            this.picAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnh.Location = new System.Drawing.Point(65, 205);
            this.picAnh.Name = "picAnh";
            this.picAnh.Size = new System.Drawing.Size(120, 120);
            this.picAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAnh.TabIndex = 9;
            this.picAnh.TabStop = false;
            this.picAnh.Click += new System.EventHandler(this.picAnh_Click);
            // 
            // btnChonAnh
            // 
            this.btnChonAnh.Location = new System.Drawing.Point(190, 240);
            this.btnChonAnh.Name = "btnChonAnh";
            this.btnChonAnh.Size = new System.Drawing.Size(30, 30);
            this.btnChonAnh.TabIndex = 10;
            this.btnChonAnh.Text = "...";
            this.btnChonAnh.UseVisualStyleBackColor = true;
            this.btnChonAnh.Click += new System.EventHandler(this.picAnh_Click);
            // 
            // btnAddUpdate
            // 
            this.btnAddUpdate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddUpdate.Location = new System.Drawing.Point(20, 350);
            this.btnAddUpdate.Name = "btnAddUpdate";
            this.btnAddUpdate.Size = new System.Drawing.Size(100, 35);
            this.btnAddUpdate.TabIndex = 11;
            this.btnAddUpdate.Text = "Add / Update";
            this.btnAddUpdate.UseVisualStyleBackColor = true;
            this.btnAddUpdate.Click += new System.EventHandler(this.btnAddUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.Location = new System.Drawing.Point(140, 350);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 35);
            this.btnDelete.TabIndex = 12;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btndl_Click);
            // 
            // dgvSinhVien
            // 
            this.dgvSinhVien.AllowUserToAddRows = false;
            this.dgvSinhVien.AllowUserToDeleteRows = false;
            this.dgvSinhVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSinhVien.ColumnHeadersHeight = 29;
            this.dgvSinhVien.Location = new System.Drawing.Point(290, 80);
            this.dgvSinhVien.Name = "dgvSinhVien";
            this.dgvSinhVien.ReadOnly = true;
            this.dgvSinhVien.RowHeadersWidth = 51;
            this.dgvSinhVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSinhVien.Size = new System.Drawing.Size(600, 350);
            this.dgvSinhVien.TabIndex = 2;
            this.dgvSinhVien.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSinhVien_CellContentClick);
            // 
            // chkChuyenNganh
            // 
            this.chkChuyenNganh.AutoSize = true;
            this.chkChuyenNganh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkChuyenNganh.Location = new System.Drawing.Point(725, 47);
            this.chkChuyenNganh.Name = "chkChuyenNganh";
            this.chkChuyenNganh.Size = new System.Drawing.Size(213, 27);
            this.chkChuyenNganh.TabIndex = 3;
            this.chkChuyenNganh.Text = "Chưa ĐK chuyên ngành";
            this.chkChuyenNganh.UseVisualStyleBackColor = true;
            this.chkChuyenNganh.CheckedChanged += new System.EventHandler(this.chkChuyenNganh_CheckedChanged);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(950, 500);
            this.Controls.Add(this.chkChuyenNganh);
            this.Controls.Add(this.dgvSinhVien);
            this.Controls.Add(this.groupBoxInfo);
            this.Controls.Add(this.labelTitle);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Sinh Viên";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBoxInfo.ResumeLayout(false);
            this.groupBoxInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.GroupBox groupBoxInfo;
        private System.Windows.Forms.Label labelMaSV;
        private System.Windows.Forms.Label labelHoTen;
        private System.Windows.Forms.Label labelKhoa;
        private System.Windows.Forms.Label labelDiemTB;
        private System.Windows.Forms.Label labelAnh;
        private System.Windows.Forms.TextBox txtMaSV;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.ComboBox cmbKhoa;
        private System.Windows.Forms.TextBox txtDiemTB;
        private System.Windows.Forms.PictureBox picAnh;
        private System.Windows.Forms.Button btnChonAnh;
        private System.Windows.Forms.Button btnAddUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvSinhVien;
        private System.Windows.Forms.CheckBox chkChuyenNganh;
    }
}