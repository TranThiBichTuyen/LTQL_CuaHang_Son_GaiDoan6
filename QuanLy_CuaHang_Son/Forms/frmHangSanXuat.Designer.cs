namespace QuanLy_CuaHang_Son.Forms
{
    partial class frmHangSanXuat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHangSanXuat));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnThem = new Button();
            btnLuu = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            groupBox1 = new GroupBox();
            btnTimKiem = new Button();
            btnXuat = new Button();
            btnNhap = new Button();
            label4 = new Label();
            cboTinh = new ComboBox();
            txtDiaChiHangSanXuat = new TextBox();
            label3 = new Label();
            txtSĐTHangSanXuat = new TextBox();
            label1 = new Label();
            txtTenHangSanXuat = new TextBox();
            label2 = new Label();
            groupBox2 = new GroupBox();
            dataGridView = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenHangSanXuat = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            SoDienThoai = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThoat.Image = (Image)resources.GetObject("btnThoat.Image");
            btnThoat.ImageAlign = ContentAlignment.MiddleLeft;
            btnThoat.Location = new Point(1148, 131);
            btnThoat.MinimumSize = new Size(100, 35);
            btnThoat.Name = "btnThoat";
            btnThoat.Padding = new Padding(5, 0, 0, 0);
            btnThoat.Size = new Size(116, 35);
            btnThoat.TabIndex = 2;
            btnThoat.Text = "Thoát";
            btnThoat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHuyBo.Image = (Image)resources.GetObject("btnHuyBo.Image");
            btnHuyBo.ImageAlign = ContentAlignment.MiddleLeft;
            btnHuyBo.Location = new Point(1008, 131);
            btnHuyBo.MinimumSize = new Size(100, 35);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Padding = new Padding(5, 0, 0, 0);
            btnHuyBo.Size = new Size(126, 35);
            btnHuyBo.TabIndex = 2;
            btnHuyBo.Text = "Huỷ Bỏ";
            btnHuyBo.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThem.Image = (Image)resources.GetObject("btnThem.Image");
            btnThem.ImageAlign = ContentAlignment.MiddleLeft;
            btnThem.Location = new Point(24, 131);
            btnThem.MinimumSize = new Size(100, 35);
            btnThem.Name = "btnThem";
            btnThem.Padding = new Padding(5, 0, 0, 0);
            btnThem.Size = new Size(100, 35);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLuu.Image = (Image)resources.GetObject("btnLuu.Image");
            btnLuu.ImageAlign = ContentAlignment.MiddleLeft;
            btnLuu.Location = new Point(372, 131);
            btnLuu.MinimumSize = new Size(100, 35);
            btnLuu.Name = "btnLuu";
            btnLuu.Padding = new Padding(5, 0, 0, 0);
            btnLuu.Size = new Size(100, 35);
            btnLuu.TabIndex = 2;
            btnLuu.Text = "Lưu";
            btnLuu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSua.Image = (Image)resources.GetObject("btnSua.Image");
            btnSua.ImageAlign = ContentAlignment.MiddleLeft;
            btnSua.Location = new Point(138, 131);
            btnSua.MinimumSize = new Size(100, 35);
            btnSua.Name = "btnSua";
            btnSua.Padding = new Padding(5, 0, 0, 0);
            btnSua.Size = new Size(100, 35);
            btnSua.TabIndex = 2;
            btnSua.Text = "Sửa ";
            btnSua.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnXoa.Image = (Image)resources.GetObject("btnXoa.Image");
            btnXoa.ImageAlign = ContentAlignment.MiddleLeft;
            btnXoa.Location = new Point(252, 131);
            btnXoa.MinimumSize = new Size(100, 35);
            btnXoa.Name = "btnXoa";
            btnXoa.Padding = new Padding(5, 0, 0, 0);
            btnXoa.Size = new Size(106, 35);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xoá";
            btnXoa.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cboTinh);
            groupBox1.Controls.Add(txtDiaChiHangSanXuat);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtSĐTHangSanXuat);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtTenHangSanXuat);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(16, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1287, 179);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin hãng sản xuất";
            // 
            // btnTimKiem
            // 
            btnTimKiem.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTimKiem.Image = (Image)resources.GetObject("btnTimKiem.Image");
            btnTimKiem.ImageAlign = ContentAlignment.MiddleLeft;
            btnTimKiem.Location = new Point(486, 131);
            btnTimKiem.MinimumSize = new Size(100, 35);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Padding = new Padding(5, 0, 0, 0);
            btnTimKiem.Size = new Size(137, 35);
            btnTimKiem.TabIndex = 12;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnXuat
            // 
            btnXuat.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnXuat.Image = (Image)resources.GetObject("btnXuat.Image");
            btnXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnXuat.Location = new Point(828, 131);
            btnXuat.MinimumSize = new Size(100, 35);
            btnXuat.Name = "btnXuat";
            btnXuat.Padding = new Padding(5, 0, 0, 0);
            btnXuat.Size = new Size(166, 35);
            btnXuat.TabIndex = 11;
            btnXuat.Text = "Xuất Excel";
            btnXuat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnNhap
            // 
            btnNhap.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNhap.Image = (Image)resources.GetObject("btnNhap.Image");
            btnNhap.ImageAlign = ContentAlignment.MiddleLeft;
            btnNhap.Location = new Point(637, 131);
            btnNhap.MinimumSize = new Size(100, 35);
            btnNhap.Name = "btnNhap";
            btnNhap.Padding = new Padding(5, 0, 0, 0);
            btnNhap.Size = new Size(177, 35);
            btnNhap.TabIndex = 10;
            btnNhap.Text = "Nhập Excel";
            btnNhap.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(744, 76);
            label4.MinimumSize = new Size(100, 35);
            label4.Name = "label4";
            label4.Size = new Size(145, 35);
            label4.TabIndex = 9;
            label4.Text = "Tỉnh/ Thành phố:";
            // 
            // cboTinh
            // 
            cboTinh.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboTinh.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboTinh.FormattingEnabled = true;
            cboTinh.Items.AddRange(new object[] { "An Giang", "", "Bạc Liêu", "", "Bà Rịa – Vũng Tàu", "", "Bến Tre", "", "Bình Dương", "", "Bình Phước", "", "Cà Mau", "", "Đồng Nai", "", "Đồng Tháp", "", "Hậu Giang", "", "Kiên Giang", "", "Long An", "", "Sóc Trăng", "", "Tây Ninh", "", "Tiền Giang", "", "TP. Cần Thơ", "", "TP. Hồ Chí Minh", "", "Trà Vinh", "", "Vĩnh Long" });
            cboTinh.Location = new Point(930, 68);
            cboTinh.MinimumSize = new Size(100, 0);
            cboTinh.Name = "cboTinh";
            cboTinh.Size = new Size(275, 30);
            cboTinh.TabIndex = 8;
            cboTinh.SelectedIndexChanged += cboTinh_SelectedIndexChanged;
            // 
            // txtDiaChiHangSanXuat
            // 
            txtDiaChiHangSanXuat.Location = new Point(305, 71);
            txtDiaChiHangSanXuat.MinimumSize = new Size(100, 35);
            txtDiaChiHangSanXuat.Name = "txtDiaChiHangSanXuat";
            txtDiaChiHangSanXuat.Size = new Size(280, 35);
            txtDiaChiHangSanXuat.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(103, 76);
            label3.MinimumSize = new Size(100, 35);
            label3.Name = "label3";
            label3.Size = new Size(125, 35);
            label3.TabIndex = 6;
            label3.Text = "Địa chỉ cụ thể:";
            // 
            // txtSĐTHangSanXuat
            // 
            txtSĐTHangSanXuat.Location = new Point(930, 25);
            txtSĐTHangSanXuat.MaxLength = 10;
            txtSĐTHangSanXuat.MinimumSize = new Size(100, 35);
            txtSĐTHangSanXuat.Name = "txtSĐTHangSanXuat";
            txtSĐTHangSanXuat.Size = new Size(275, 35);
            txtSĐTHangSanXuat.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(744, 33);
            label1.MinimumSize = new Size(100, 35);
            label1.Name = "label1";
            label1.Size = new Size(148, 35);
            label1.TabIndex = 4;
            label1.Text = "Số điện thoại (*):";
            // 
            // txtTenHangSanXuat
            // 
            txtTenHangSanXuat.Location = new Point(304, 29);
            txtTenHangSanXuat.MinimumSize = new Size(100, 35);
            txtTenHangSanXuat.Name = "txtTenHangSanXuat";
            txtTenHangSanXuat.Size = new Size(281, 35);
            txtTenHangSanXuat.TabIndex = 3;
            txtTenHangSanXuat.TextChanged += txtTenHangSanXuat_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(103, 33);
            label2.MinimumSize = new Size(100, 35);
            label2.Name = "label2";
            label2.Size = new Size(183, 35);
            label2.TabIndex = 0;
            label2.Text = "Tên hãng sản xuất (*):";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView);
            groupBox2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(16, 197);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1287, 266);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách hãng sản xuất";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, TenHangSanXuat, DiaChi, SoDienThoai });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(3, 26);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(1281, 237);
            dataGridView.TabIndex = 0;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            ID.DefaultCellStyle = dataGridViewCellStyle1;
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // TenHangSanXuat
            // 
            TenHangSanXuat.DataPropertyName = "TenHangSanXuat";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            TenHangSanXuat.DefaultCellStyle = dataGridViewCellStyle2;
            TenHangSanXuat.HeaderText = "Tên hãng sản xuất";
            TenHangSanXuat.MinimumWidth = 6;
            TenHangSanXuat.Name = "TenHangSanXuat";
            TenHangSanXuat.ReadOnly = true;
            // 
            // DiaChi
            // 
            DiaChi.DataPropertyName = "DiaChi";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DiaChi.DefaultCellStyle = dataGridViewCellStyle3;
            DiaChi.HeaderText = "Địa chỉ";
            DiaChi.MinimumWidth = 6;
            DiaChi.Name = "DiaChi";
            DiaChi.ReadOnly = true;
            // 
            // SoDienThoai
            // 
            SoDienThoai.DataPropertyName = "SoDienThoai";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            SoDienThoai.DefaultCellStyle = dataGridViewCellStyle4;
            SoDienThoai.HeaderText = "Số điện thoại";
            SoDienThoai.MinimumWidth = 6;
            SoDienThoai.Name = "SoDienThoai";
            SoDienThoai.ReadOnly = true;
            // 
            // frmHangSanXuat
            // 
            ClientSize = new Size(1315, 469);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmHangSanXuat";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hãng Sản Xuất";
            Load += frmHangSanXuat_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            // 
            // frmHangSanXuat
            // 
            //            AutoScaleDimensions = new SizeF(8F, 20F);
            //          AutoScaleMode = AutoScaleMode.Font;
            //        ClientSize = new Size(1083, 450);
            //      Name = "frmHangSanXuat";
            //    Text = "frmHangSanXuat";
            //            Load += frmHangSanXuat_Load;
            //            ResumeLayout(false);
        }

        #endregion

        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnThem;
        private Button btnLuu;
        private Button btnSua;
        private Button btnXoa;
        private GroupBox groupBox1;
        private TextBox txtTenHangSanXuat;
        private Label label2;
        private GroupBox groupBox2;
        private DataGridView dataGridView;
        private TextBox txtDiaChiHangSanXuat;
        private Label label3;
        private TextBox txtSĐTHangSanXuat;
        private Label label1;
        private ComboBox cboTinh;
        private Label label4;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenHangSanXuat;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn SoDienThoai;
        private Button btnXuat;
        private Button btnNhap;
        private Button btnTimKiem;
    }
}