using System;
using System.Drawing;
using System.Windows.Forms;

namespace BilliardsClub.GUI
{
    partial class frmQuanLyMenu
    {
        private System.ComponentModel.IContainer components = null!;
        private TabControl tabQuanLy = null!;
        private TabPage tpMenuDichVu = null!;
        private TabPage tpBanBida = null!;

        // Tab 1: MenuDichVu
        private GroupBox gbMenuInput = null!;
        private Label lblMaDV = null!;
        private TextBox txtMaDV = null!;
        private Label lblTenDV = null!;
        private TextBox txtTenDV = null!;
        private Label lblLoaiDV = null!;
        private ComboBox cboLoaiDV = null!;
        private Label lblDonGia = null!;
        private NumericUpDown nudDonGia = null!;
        private Label lblTonKho = null!;
        private NumericUpDown nudTonKho = null!;
        private Button btnThemDV = null!;
        private Button btnSuaDV = null!;
        private Button btnXoaDV = null!;
        private Button btnMoiDV = null!;

        private Panel pnlTimKiemDV = null!;
        private Label lblTimDV = null!;
        private TextBox txtTimDV = null!;
        private ComboBox cboLocLoaiDV = null!;
        private Button btnTimDV = null!;
        private DataGridView dgvMenu = null!;
        private DataGridViewTextBoxColumn colMaDV = null!;
        private DataGridViewTextBoxColumn colTenDV = null!;
        private DataGridViewTextBoxColumn colLoaiDV = null!;
        private DataGridViewTextBoxColumn colDonGia = null!;
        private DataGridViewTextBoxColumn colTonKho = null!;

        // Tab 2: BanBida
        private GroupBox gbBanInput = null!;
        private Label lblMaBan = null!;
        private TextBox txtMaBan = null!;
        private Label lblTenBan = null!;
        private TextBox txtTenBan = null!;
        private Label lblLoaiBan = null!;
        private ComboBox cboLoaiBan = null!;
        private Label lblGiaGio = null!;
        private NumericUpDown nudGiaGio = null!;
        private Label lblTrangThai = null!;
        private ComboBox cboTrangThai = null!;
        private Button btnThemBan = null!;
        private Button btnSuaBan = null!;
        private Button btnXoaBan = null!;
        private Button btnMoiBan = null!;

        private DataGridView dgvBan = null!;
        private DataGridViewTextBoxColumn colMaBan = null!;
        private DataGridViewTextBoxColumn colTenBan = null!;
        private DataGridViewTextBoxColumn colLoaiBan = null!;
        private DataGridViewTextBoxColumn colGiaGio = null!;
        private DataGridViewTextBoxColumn colTrangThai = null!;

        private ErrorProvider errQL = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tabQuanLy = new TabControl();
            tpMenuDichVu = new TabPage();
            tpBanBida = new TabPage();

            gbMenuInput = new GroupBox();
            lblMaDV = new Label();
            txtMaDV = new TextBox();
            lblTenDV = new Label();
            txtTenDV = new TextBox();
            lblLoaiDV = new Label();
            cboLoaiDV = new ComboBox();
            lblDonGia = new Label();
            nudDonGia = new NumericUpDown();
            lblTonKho = new Label();
            nudTonKho = new NumericUpDown();
            btnThemDV = new Button();
            btnSuaDV = new Button();
            btnXoaDV = new Button();
            btnMoiDV = new Button();

            pnlTimKiemDV = new Panel();
            lblTimDV = new Label();
            txtTimDV = new TextBox();
            cboLocLoaiDV = new ComboBox();
            btnTimDV = new Button();
            dgvMenu = new DataGridView();
            colMaDV = new DataGridViewTextBoxColumn();
            colTenDV = new DataGridViewTextBoxColumn();
            colLoaiDV = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colTonKho = new DataGridViewTextBoxColumn();

            gbBanInput = new GroupBox();
            lblMaBan = new Label();
            txtMaBan = new TextBox();
            lblTenBan = new Label();
            txtTenBan = new TextBox();
            lblLoaiBan = new Label();
            cboLoaiBan = new ComboBox();
            lblGiaGio = new Label();
            nudGiaGio = new NumericUpDown();
            lblTrangThai = new Label();
            cboTrangThai = new ComboBox();
            btnThemBan = new Button();
            btnSuaBan = new Button();
            btnXoaBan = new Button();
            btnMoiBan = new Button();

            dgvBan = new DataGridView();
            colMaBan = new DataGridViewTextBoxColumn();
            colTenBan = new DataGridViewTextBoxColumn();
            colLoaiBan = new DataGridViewTextBoxColumn();
            colGiaGio = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();

            errQL = new ErrorProvider(components);

            tabQuanLy.SuspendLayout();
            tpMenuDichVu.SuspendLayout();
            tpBanBida.SuspendLayout();
            gbMenuInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDonGia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTonKho).BeginInit();
            pnlTimKiemDV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).BeginInit();
            gbBanInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudGiaGio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errQL).BeginInit();
            SuspendLayout();

            // tabQuanLy
            tabQuanLy.Controls.Add(tpMenuDichVu);
            tabQuanLy.Controls.Add(tpBanBida);
            tabQuanLy.Dock = DockStyle.Fill;
            tabQuanLy.Location = new Point(0, 0);
            tabQuanLy.Name = "tabQuanLy";
            tabQuanLy.Size = new Size(920, 580);
            tabQuanLy.TabIndex = 0;

            // tpMenuDichVu
            tpMenuDichVu.Controls.Add(dgvMenu);
            tpMenuDichVu.Controls.Add(pnlTimKiemDV);
            tpMenuDichVu.Controls.Add(gbMenuInput);
            tpMenuDichVu.Name = "tpMenuDichVu";
            tpMenuDichVu.Padding = new Padding(8);
            tpMenuDichVu.Text = "Quản lý Menu Dịch vụ && Kho";
            tpMenuDichVu.UseVisualStyleBackColor = true;

            // gbMenuInput
            gbMenuInput.Controls.Add(lblMaDV);
            gbMenuInput.Controls.Add(txtMaDV);
            gbMenuInput.Controls.Add(lblTenDV);
            gbMenuInput.Controls.Add(txtTenDV);
            gbMenuInput.Controls.Add(lblLoaiDV);
            gbMenuInput.Controls.Add(cboLoaiDV);
            gbMenuInput.Controls.Add(lblDonGia);
            gbMenuInput.Controls.Add(nudDonGia);
            gbMenuInput.Controls.Add(lblTonKho);
            gbMenuInput.Controls.Add(nudTonKho);
            gbMenuInput.Controls.Add(btnThemDV);
            gbMenuInput.Controls.Add(btnSuaDV);
            gbMenuInput.Controls.Add(btnXoaDV);
            gbMenuInput.Controls.Add(btnMoiDV);
            gbMenuInput.Dock = DockStyle.Top;
            gbMenuInput.Height = 140;
            gbMenuInput.Name = "gbMenuInput";
            gbMenuInput.TabStop = false;
            gbMenuInput.Text = "Thông tin Dịch vụ / Đồ ăn / Nước uống / Phụ kiện";

            lblMaDV.AutoSize = true;
            lblMaDV.Location = new Point(14, 28);
            lblMaDV.Text = "Mã DV:";

            txtMaDV.Location = new Point(82, 24);
            txtMaDV.ReadOnly = true;
            txtMaDV.Size = new Size(80, 23);

            lblTenDV.AutoSize = true;
            lblTenDV.Location = new Point(185, 28);
            lblTenDV.Text = "Tên dịch vụ:";

            txtTenDV.Location = new Point(268, 24);
            txtTenDV.Size = new Size(270, 23);

            lblLoaiDV.AutoSize = true;
            lblLoaiDV.Location = new Point(565, 28);
            lblLoaiDV.Text = "Loại DV:";

            cboLoaiDV.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiDV.Location = new Point(632, 24);
            cboLoaiDV.Size = new Size(170, 23);

            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(14, 64);
            lblDonGia.Text = "Đơn giá:";

            nudDonGia.Increment = 1000;
            nudDonGia.Location = new Point(82, 60);
            nudDonGia.Maximum = 10000000;
            nudDonGia.Size = new Size(150, 23);
            nudDonGia.ThousandsSeparator = true;

            lblTonKho.AutoSize = true;
            lblTonKho.Location = new Point(260, 64);
            lblTonKho.Text = "Tồn kho:";

            nudTonKho.Location = new Point(328, 60);
            nudTonKho.Maximum = 100000;
            nudTonKho.Size = new Size(110, 23);

            btnThemDV.Location = new Point(14, 96);
            btnThemDV.Size = new Size(100, 30);
            btnThemDV.Text = "Thêm mới";
            btnThemDV.UseVisualStyleBackColor = true;
            btnThemDV.Click += btnThemDV_Click;

            btnSuaDV.Location = new Point(124, 96);
            btnSuaDV.Size = new Size(100, 30);
            btnSuaDV.Text = "Cập nhật";
            btnSuaDV.UseVisualStyleBackColor = true;
            btnSuaDV.Click += btnSuaDV_Click;

            btnXoaDV.Location = new Point(234, 96);
            btnXoaDV.Size = new Size(100, 30);
            btnXoaDV.Text = "Xóa";
            btnXoaDV.UseVisualStyleBackColor = true;
            btnXoaDV.Click += btnXoaDV_Click;

            btnMoiDV.Location = new Point(344, 96);
            btnMoiDV.Size = new Size(100, 30);
            btnMoiDV.Text = "Làm mới";
            btnMoiDV.UseVisualStyleBackColor = true;
            btnMoiDV.Click += btnMoiDV_Click;

            // pnlTimKiemDV
            pnlTimKiemDV.Controls.Add(lblTimDV);
            pnlTimKiemDV.Controls.Add(txtTimDV);
            pnlTimKiemDV.Controls.Add(cboLocLoaiDV);
            pnlTimKiemDV.Controls.Add(btnTimDV);
            pnlTimKiemDV.Dock = DockStyle.Top;
            pnlTimKiemDV.Height = 40;

            lblTimDV.AutoSize = true;
            lblTimDV.Location = new Point(6, 12);
            lblTimDV.Text = "Tìm kiếm:";

            txtTimDV.Location = new Point(74, 8);
            txtTimDV.Size = new Size(240, 23);

            cboLocLoaiDV.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocLoaiDV.Location = new Point(324, 8);
            cboLocLoaiDV.Size = new Size(150, 23);

            btnTimDV.Location = new Point(484, 7);
            btnTimDV.Size = new Size(95, 25);
            btnTimDV.Text = "Tìm / Lọc";
            btnTimDV.UseVisualStyleBackColor = true;
            btnTimDV.Click += btnTimDV_Click;

            // dgvMenu
            dgvMenu.AllowUserToAddRows = false;
            dgvMenu.AllowUserToDeleteRows = false;
            dgvMenu.AutoGenerateColumns = false;
            dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMenu.Columns.AddRange(new DataGridViewColumn[] { colMaDV, colTenDV, colLoaiDV, colDonGia, colTonKho });
            dgvMenu.Dock = DockStyle.Fill;
            dgvMenu.MultiSelect = false;
            dgvMenu.ReadOnly = true;
            dgvMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMenu.SelectionChanged += dgvMenu_SelectionChanged;

            colMaDV.DataPropertyName = "MaDV";
            colMaDV.FillWeight = 12F;
            colMaDV.HeaderText = "Mã DV";
            colMaDV.Name = "colMaDV";

            colTenDV.DataPropertyName = "TenDV";
            colTenDV.FillWeight = 40F;
            colTenDV.HeaderText = "Tên dịch vụ";
            colTenDV.Name = "colTenDV";

            colLoaiDV.DataPropertyName = "LoaiDV";
            colLoaiDV.FillWeight = 20F;
            colLoaiDV.HeaderText = "Loại dịch vụ";
            colLoaiDV.Name = "colLoaiDV";

            colDonGia.DataPropertyName = "DonGia";
            colDonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDonGia.DefaultCellStyle.Format = "N0";
            colDonGia.FillWeight = 15F;
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.Name = "colDonGia";

            colTonKho.DataPropertyName = "TonKho";
            colTonKho.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTonKho.FillWeight = 13F;
            colTonKho.HeaderText = "Tồn kho";
            colTonKho.Name = "colTonKho";

            // tpBanBida
            tpBanBida.Controls.Add(dgvBan);
            tpBanBida.Controls.Add(gbBanInput);
            tpBanBida.Name = "tpBanBida";
            tpBanBida.Padding = new Padding(8);
            tpBanBida.Text = "Quản lý Danh sách Bàn Bida";
            tpBanBida.UseVisualStyleBackColor = true;

            gbBanInput.Controls.Add(lblMaBan);
            gbBanInput.Controls.Add(txtMaBan);
            gbBanInput.Controls.Add(lblTenBan);
            gbBanInput.Controls.Add(txtTenBan);
            gbBanInput.Controls.Add(lblLoaiBan);
            gbBanInput.Controls.Add(cboLoaiBan);
            gbBanInput.Controls.Add(lblGiaGio);
            gbBanInput.Controls.Add(nudGiaGio);
            gbBanInput.Controls.Add(lblTrangThai);
            gbBanInput.Controls.Add(cboTrangThai);
            gbBanInput.Controls.Add(btnThemBan);
            gbBanInput.Controls.Add(btnSuaBan);
            gbBanInput.Controls.Add(btnXoaBan);
            gbBanInput.Controls.Add(btnMoiBan);
            gbBanInput.Dock = DockStyle.Top;
            gbBanInput.Height = 140;
            gbBanInput.TabStop = false;
            gbBanInput.Text = "Thông tin Bàn Bida";

            lblMaBan.AutoSize = true;
            lblMaBan.Location = new Point(14, 28);
            lblMaBan.Text = "Mã bàn:";

            txtMaBan.Location = new Point(82, 24);
            txtMaBan.ReadOnly = true;
            txtMaBan.Size = new Size(80, 23);

            lblTenBan.AutoSize = true;
            lblTenBan.Location = new Point(185, 28);
            lblTenBan.Text = "Tên bàn:";

            txtTenBan.Location = new Point(256, 24);
            txtTenBan.Size = new Size(250, 23);

            lblLoaiBan.AutoSize = true;
            lblLoaiBan.Location = new Point(530, 28);
            lblLoaiBan.Text = "Loại bàn:";

            cboLoaiBan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiBan.Location = new Point(598, 24);
            cboLoaiBan.Size = new Size(170, 23);

            lblGiaGio.AutoSize = true;
            lblGiaGio.Location = new Point(14, 64);
            lblGiaGio.Text = "Giá / giờ:";

            nudGiaGio.Increment = 5000;
            nudGiaGio.Location = new Point(82, 60);
            nudGiaGio.Maximum = 5000000;
            nudGiaGio.Size = new Size(150, 23);
            nudGiaGio.ThousandsSeparator = true;
            nudGiaGio.Value = 60000;

            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(260, 64);
            lblTrangThai.Text = "Trạng thái:";

            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Location = new Point(338, 60);
            cboTrangThai.Size = new Size(150, 23);

            btnThemBan.Location = new Point(14, 96);
            btnThemBan.Size = new Size(100, 30);
            btnThemBan.Text = "Thêm bàn";
            btnThemBan.UseVisualStyleBackColor = true;
            btnThemBan.Click += btnThemBan_Click;

            btnSuaBan.Location = new Point(124, 96);
            btnSuaBan.Size = new Size(100, 30);
            btnSuaBan.Text = "Cập nhật";
            btnSuaBan.UseVisualStyleBackColor = true;
            btnSuaBan.Click += btnSuaBan_Click;

            btnXoaBan.Location = new Point(234, 96);
            btnXoaBan.Size = new Size(100, 30);
            btnXoaBan.Text = "Xóa";
            btnXoaBan.UseVisualStyleBackColor = true;
            btnXoaBan.Click += btnXoaBan_Click;

            btnMoiBan.Location = new Point(344, 96);
            btnMoiBan.Size = new Size(100, 30);
            btnMoiBan.Text = "Làm mới";
            btnMoiBan.UseVisualStyleBackColor = true;
            btnMoiBan.Click += btnMoiBan_Click;

            dgvBan.AllowUserToAddRows = false;
            dgvBan.AllowUserToDeleteRows = false;
            dgvBan.AutoGenerateColumns = false;
            dgvBan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBan.Columns.AddRange(new DataGridViewColumn[] { colMaBan, colTenBan, colLoaiBan, colGiaGio, colTrangThai });
            dgvBan.Dock = DockStyle.Fill;
            dgvBan.MultiSelect = false;
            dgvBan.ReadOnly = true;
            dgvBan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBan.SelectionChanged += dgvBan_SelectionChanged;

            colMaBan.DataPropertyName = "MaBan";
            colMaBan.FillWeight = 12F;
            colMaBan.HeaderText = "Mã bàn";
            colMaBan.Name = "colMaBan";

            colTenBan.DataPropertyName = "TenBan";
            colTenBan.FillWeight = 32F;
            colTenBan.HeaderText = "Tên bàn";
            colTenBan.Name = "colTenBan";

            colLoaiBan.DataPropertyName = "LoaiBan";
            colLoaiBan.FillWeight = 24F;
            colLoaiBan.HeaderText = "Loại bàn";
            colLoaiBan.Name = "colLoaiBan";

            colGiaGio.DataPropertyName = "GiaTheoGio";
            colGiaGio.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colGiaGio.DefaultCellStyle.Format = "N0";
            colGiaGio.FillWeight = 16F;
            colGiaGio.HeaderText = "Giá theo giờ";
            colGiaGio.Name = "colGiaGio";

            colTrangThai.DataPropertyName = "TrangThai";
            colTrangThai.FillWeight = 16F;
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.Name = "colTrangThai";

            errQL.ContainerControl = this;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 580);
            Controls.Add(tabQuanLy);
            Name = "frmQuanLyMenu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Menu Dịch vụ, Tồn kho & Danh sách Bàn Bida";
            Load += frmQuanLyMenu_Load;

            tabQuanLy.ResumeLayout(false);
            tpMenuDichVu.ResumeLayout(false);
            tpMenuDichVu.PerformLayout();
            tpBanBida.ResumeLayout(false);
            tpBanBida.PerformLayout();
            gbMenuInput.ResumeLayout(false);
            gbMenuInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDonGia).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTonKho).EndInit();
            pnlTimKiemDV.ResumeLayout(false);
            pnlTimKiemDV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).EndInit();
            gbBanInput.ResumeLayout(false);
            gbBanInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudGiaGio).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)errQL).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
