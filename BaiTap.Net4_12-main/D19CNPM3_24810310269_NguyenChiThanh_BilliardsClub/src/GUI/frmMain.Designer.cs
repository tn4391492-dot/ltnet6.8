using System;
using System.Drawing;
using System.Windows.Forms;

namespace BilliardsClub.GUI
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null!;
        private MenuStrip menuStrip1 = null!;
        private ToolStripMenuItem mnuHeThong = null!;
        private ToolStripMenuItem mnuLamMoi = null!;
        private ToolStripMenuItem mnuQuanLyMenu = null!;
        private ToolStripSeparator mnuSep1 = null!;
        private ToolStripMenuItem mnuThoat = null!;
        private ToolStripMenuItem mnuBaoCao = null!;
        private ToolStripMenuItem mnuMoBaoCao = null!;

        private StatusStrip statusStrip1 = null!;
        private ToolStripStatusLabel sslThongKeBan = null!;
        private ToolStripStatusLabel sslTrangThai = null!;
        private ToolStripStatusLabel sslDongHo = null!;

        private TableLayoutPanel tlpMain = null!;
        private GroupBox gbSoDoBan = null!;
        private Panel pnlLocBan = null!;
        private Label lblLocLoaiBan = null!;
        private ComboBox cboLocLoaiBan = null!;
        private Button btnLamMoi = null!;
        private Button btnQuanLyMenu = null!;
        private Button btnBaoCaoNhanh = null!;
        private FlowLayoutPanel flpBanBida = null!;

        private GroupBox gbThaoTacBan = null!;
        private Label lblBanDangChon = null!;
        private Label lblLoaiVaGia = null!;
        private Label lblTrangThaiBan = null!;
        private Label lblGioBatDau = null!;
        private Label lblThoiGianChoi = null!;
        private Button btnMoBan = null!;
        private Button btnBaoTri = null!;
        private Label lblChuyenSang = null!;
        private ComboBox cboBanChuyen = null!;
        private Button btnChuyenBan = null!;

        private GroupBox gbDichVu = null!;
        private Panel pnlChonDichVu = null!;
        private Label lblChonDichVu = null!;
        private ComboBox cboDichVu = null!;
        private Label lblSoLuong = null!;
        private NumericUpDown nudSoLuong = null!;
        private Button btnThemMon = null!;
        private Button btnGiamSL = null!;
        private Button btnXoaMon = null!;
        private DataGridView dgvDichVu = null!;
        private DataGridViewTextBoxColumn colMaDV = null!;
        private DataGridViewTextBoxColumn colTenDV = null!;
        private DataGridViewTextBoxColumn colLoaiDV = null!;
        private DataGridViewTextBoxColumn colSoLuong = null!;
        private DataGridViewTextBoxColumn colDonGia = null!;
        private DataGridViewTextBoxColumn colThanhTien = null!;

        private GroupBox gbTamTinh = null!;
        private Label lblMaHD = null!;
        private Label lblTienGioTamTinh = null!;
        private Label lblTienDichVu = null!;
        private Label lblTongTamTinh = null!;
        private Button btnThanhToan = null!;

        private System.Windows.Forms.Timer tmrThoiGian = null!;
        private ErrorProvider errMain = null!;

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
            menuStrip1 = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuLamMoi = new ToolStripMenuItem();
            mnuQuanLyMenu = new ToolStripMenuItem();
            mnuSep1 = new ToolStripSeparator();
            mnuThoat = new ToolStripMenuItem();
            mnuBaoCao = new ToolStripMenuItem();
            mnuMoBaoCao = new ToolStripMenuItem();

            statusStrip1 = new StatusStrip();
            sslThongKeBan = new ToolStripStatusLabel();
            sslTrangThai = new ToolStripStatusLabel();
            sslDongHo = new ToolStripStatusLabel();

            tlpMain = new TableLayoutPanel();
            gbSoDoBan = new GroupBox();
            pnlLocBan = new Panel();
            lblLocLoaiBan = new Label();
            cboLocLoaiBan = new ComboBox();
            btnLamMoi = new Button();
            btnQuanLyMenu = new Button();
            btnBaoCaoNhanh = new Button();
            flpBanBida = new FlowLayoutPanel();

            gbThaoTacBan = new GroupBox();
            lblBanDangChon = new Label();
            lblLoaiVaGia = new Label();
            lblTrangThaiBan = new Label();
            lblGioBatDau = new Label();
            lblThoiGianChoi = new Label();
            btnMoBan = new Button();
            btnBaoTri = new Button();
            lblChuyenSang = new Label();
            cboBanChuyen = new ComboBox();
            btnChuyenBan = new Button();

            gbDichVu = new GroupBox();
            pnlChonDichVu = new Panel();
            lblChonDichVu = new Label();
            cboDichVu = new ComboBox();
            lblSoLuong = new Label();
            nudSoLuong = new NumericUpDown();
            btnThemMon = new Button();
            btnGiamSL = new Button();
            btnXoaMon = new Button();
            dgvDichVu = new DataGridView();
            colMaDV = new DataGridViewTextBoxColumn();
            colTenDV = new DataGridViewTextBoxColumn();
            colLoaiDV = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();

            gbTamTinh = new GroupBox();
            lblMaHD = new Label();
            lblTienGioTamTinh = new Label();
            lblTienDichVu = new Label();
            lblTongTamTinh = new Label();
            btnThanhToan = new Button();

            tmrThoiGian = new System.Windows.Forms.Timer(components);
            errMain = new ErrorProvider(components);

            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            tlpMain.SuspendLayout();
            gbSoDoBan.SuspendLayout();
            pnlLocBan.SuspendLayout();
            gbThaoTacBan.SuspendLayout();
            gbDichVu.SuspendLayout();
            pnlChonDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).BeginInit();
            gbTamTinh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errMain).BeginInit();
            SuspendLayout();

            // menuStrip1
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuBaoCao });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1224, 24);
            menuStrip1.TabIndex = 0;

            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuLamMoi, mnuQuanLyMenu, mnuSep1, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Text = "Hệ thống";

            mnuLamMoi.Name = "mnuLamMoi";
            mnuLamMoi.Text = "Làm mới dữ liệu";
            mnuLamMoi.Click += mnuLamMoi_Click;

            mnuQuanLyMenu.Name = "mnuQuanLyMenu";
            mnuQuanLyMenu.Text = "Quản lý Menu Dịch vụ && Bàn Bida";
            mnuQuanLyMenu.Click += mnuQuanLyMenu_Click;

            mnuSep1.Name = "mnuSep1";

            mnuThoat.Name = "mnuThoat";
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;

            mnuBaoCao.DropDownItems.AddRange(new ToolStripItem[] { mnuMoBaoCao });
            mnuBaoCao.Name = "mnuBaoCao";
            mnuBaoCao.Text = "Báo cáo && Thống kê";

            mnuMoBaoCao.Name = "mnuMoBaoCao";
            mnuMoBaoCao.Text = "Báo cáo Doanh thu, Hiệu suất && Tồn kho";
            mnuMoBaoCao.Click += mnuMoBaoCao_Click;

            // statusStrip1
            statusStrip1.Items.AddRange(new ToolStripItem[] { sslThongKeBan, sslTrangThai, sslDongHo });
            statusStrip1.Location = new Point(0, 718);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1224, 22);
            statusStrip1.TabIndex = 1;

            sslThongKeBan.Name = "sslThongKeBan";
            sslThongKeBan.Text = "Trạng thái bàn: --";

            sslTrangThai.Name = "sslTrangThai";
            sslTrangThai.Spring = true;
            sslTrangThai.Text = "Sẵn sàng phục vụ";
            sslTrangThai.TextAlign = ContentAlignment.MiddleLeft;

            sslDongHo.Name = "sslDongHo";
            sslDongHo.Text = "00:00:00";

            // tlpMain
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            tlpMain.Controls.Add(gbSoDoBan, 0, 0);
            tlpMain.Controls.Add(gbDichVu, 1, 0);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 24);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(6);
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1224, 694);
            tlpMain.TabIndex = 2;

            // gbSoDoBan
            gbSoDoBan.Controls.Add(flpBanBida);
            gbSoDoBan.Controls.Add(pnlLocBan);
            gbSoDoBan.Controls.Add(gbThaoTacBan);
            gbSoDoBan.Dock = DockStyle.Fill;
            gbSoDoBan.Location = new Point(9, 9);
            gbSoDoBan.Name = "gbSoDoBan";
            gbSoDoBan.Padding = new Padding(6);
            gbSoDoBan.Size = new Size(647, 676);
            gbSoDoBan.TabIndex = 0;
            gbSoDoBan.TabStop = false;
            gbSoDoBan.Text = "Sơ đồ Bàn Bida Trực quan (Timer Thời gian thực)";

            // pnlLocBan
            pnlLocBan.Controls.Add(lblLocLoaiBan);
            pnlLocBan.Controls.Add(cboLocLoaiBan);
            pnlLocBan.Controls.Add(btnLamMoi);
            pnlLocBan.Controls.Add(btnQuanLyMenu);
            pnlLocBan.Controls.Add(btnBaoCaoNhanh);
            pnlLocBan.Dock = DockStyle.Top;
            pnlLocBan.Location = new Point(6, 22);
            pnlLocBan.Name = "pnlLocBan";
            pnlLocBan.Size = new Size(635, 38);
            pnlLocBan.TabIndex = 0;

            lblLocLoaiBan.AutoSize = true;
            lblLocLoaiBan.Location = new Point(6, 10);
            lblLocLoaiBan.Name = "lblLocLoaiBan";
            lblLocLoaiBan.Text = "Loại bàn:";

            cboLocLoaiBan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocLoaiBan.Location = new Point(68, 6);
            cboLocLoaiBan.Name = "cboLocLoaiBan";
            cboLocLoaiBan.Size = new Size(140, 23);
            cboLocLoaiBan.TabIndex = 0;
            cboLocLoaiBan.SelectedIndexChanged += cboLocLoaiBan_SelectedIndexChanged;

            btnLamMoi.Location = new Point(216, 5);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(88, 26);
            btnLamMoi.TabIndex = 1;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;

            btnQuanLyMenu.Location = new Point(312, 5);
            btnQuanLyMenu.Name = "btnQuanLyMenu";
            btnQuanLyMenu.Size = new Size(145, 26);
            btnQuanLyMenu.TabIndex = 2;
            btnQuanLyMenu.Text = "Quản lý Menu && Bàn";
            btnQuanLyMenu.UseVisualStyleBackColor = true;
            btnQuanLyMenu.Click += mnuQuanLyMenu_Click;

            btnBaoCaoNhanh.Location = new Point(465, 5);
            btnBaoCaoNhanh.Name = "btnBaoCaoNhanh";
            btnBaoCaoNhanh.Size = new Size(158, 26);
            btnBaoCaoNhanh.TabIndex = 3;
            btnBaoCaoNhanh.Text = "Báo cáo && Thống kê";
            btnBaoCaoNhanh.UseVisualStyleBackColor = true;
            btnBaoCaoNhanh.Click += mnuMoBaoCao_Click;

            // flpBanBida
            flpBanBida.AutoScroll = true;
            flpBanBida.BorderStyle = BorderStyle.FixedSingle;
            flpBanBida.Dock = DockStyle.Fill;
            flpBanBida.Location = new Point(6, 60);
            flpBanBida.Name = "flpBanBida";
            flpBanBida.Padding = new Padding(8);
            flpBanBida.Size = new Size(635, 444);
            flpBanBida.TabIndex = 1;

            // gbThaoTacBan
            gbThaoTacBan.Controls.Add(lblBanDangChon);
            gbThaoTacBan.Controls.Add(lblLoaiVaGia);
            gbThaoTacBan.Controls.Add(lblTrangThaiBan);
            gbThaoTacBan.Controls.Add(lblGioBatDau);
            gbThaoTacBan.Controls.Add(lblThoiGianChoi);
            gbThaoTacBan.Controls.Add(btnMoBan);
            gbThaoTacBan.Controls.Add(btnBaoTri);
            gbThaoTacBan.Controls.Add(lblChuyenSang);
            gbThaoTacBan.Controls.Add(cboBanChuyen);
            gbThaoTacBan.Controls.Add(btnChuyenBan);
            gbThaoTacBan.Dock = DockStyle.Bottom;
            gbThaoTacBan.Location = new Point(6, 504);
            gbThaoTacBan.Name = "gbThaoTacBan";
            gbThaoTacBan.Size = new Size(635, 166);
            gbThaoTacBan.TabIndex = 2;
            gbThaoTacBan.TabStop = false;
            gbThaoTacBan.Text = "Thông tin && Thao tác Bàn đang chọn";

            lblBanDangChon.AutoSize = true;
            lblBanDangChon.Font = new Font(Font, FontStyle.Bold);
            lblBanDangChon.Location = new Point(12, 24);
            lblBanDangChon.Name = "lblBanDangChon";
            lblBanDangChon.Text = "Chưa chọn bàn";

            lblLoaiVaGia.AutoSize = true;
            lblLoaiVaGia.Location = new Point(12, 48);
            lblLoaiVaGia.Name = "lblLoaiVaGia";
            lblLoaiVaGia.Text = "Loại bàn: -- | Giá giờ: --";

            lblTrangThaiBan.AutoSize = true;
            lblTrangThaiBan.Location = new Point(12, 72);
            lblTrangThaiBan.Name = "lblTrangThaiBan";
            lblTrangThaiBan.Text = "Trạng thái: --";

            lblGioBatDau.AutoSize = true;
            lblGioBatDau.Location = new Point(320, 24);
            lblGioBatDau.Name = "lblGioBatDau";
            lblGioBatDau.Text = "Giờ bắt đầu: --";

            lblThoiGianChoi.AutoSize = true;
            lblThoiGianChoi.Font = new Font(Font, FontStyle.Bold);
            lblThoiGianChoi.Location = new Point(320, 48);
            lblThoiGianChoi.Name = "lblThoiGianChoi";
            lblThoiGianChoi.Text = "Thời gian đã chơi: 00:00:00";

            btnMoBan.Location = new Point(12, 112);
            btnMoBan.Name = "btnMoBan";
            btnMoBan.Size = new Size(105, 34);
            btnMoBan.TabIndex = 0;
            btnMoBan.Text = "Mở bàn";
            btnMoBan.UseVisualStyleBackColor = true;
            btnMoBan.Click += btnMoBan_Click;

            btnBaoTri.Location = new Point(125, 112);
            btnBaoTri.Name = "btnBaoTri";
            btnBaoTri.Size = new Size(120, 34);
            btnBaoTri.TabIndex = 1;
            btnBaoTri.Text = "Bảo trì";
            btnBaoTri.UseVisualStyleBackColor = true;
            btnBaoTri.Click += btnBaoTri_Click;

            lblChuyenSang.AutoSize = true;
            lblChuyenSang.Location = new Point(265, 121);
            lblChuyenSang.Name = "lblChuyenSang";
            lblChuyenSang.Text = "Chuyển sang:";

            cboBanChuyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBanChuyen.Location = new Point(352, 117);
            cboBanChuyen.Name = "cboBanChuyen";
            cboBanChuyen.Size = new Size(155, 23);
            cboBanChuyen.TabIndex = 2;

            btnChuyenBan.Location = new Point(515, 112);
            btnChuyenBan.Name = "btnChuyenBan";
            btnChuyenBan.Size = new Size(105, 34);
            btnChuyenBan.TabIndex = 3;
            btnChuyenBan.Text = "Chuyển bàn";
            btnChuyenBan.UseVisualStyleBackColor = true;
            btnChuyenBan.Click += btnChuyenBan_Click;

            // gbDichVu
            gbDichVu.Controls.Add(dgvDichVu);
            gbDichVu.Controls.Add(pnlChonDichVu);
            gbDichVu.Controls.Add(gbTamTinh);
            gbDichVu.Dock = DockStyle.Fill;
            gbDichVu.Location = new Point(662, 9);
            gbDichVu.Name = "gbDichVu";
            gbDichVu.Padding = new Padding(6);
            gbDichVu.Size = new Size(553, 676);
            gbDichVu.TabIndex = 1;
            gbDichVu.TabStop = false;
            gbDichVu.Text = "Gọi Đồ uống / Dịch vụ && Hóa đơn (Disconnected SqlDataAdapter)";

            // pnlChonDichVu
            pnlChonDichVu.Controls.Add(lblChonDichVu);
            pnlChonDichVu.Controls.Add(cboDichVu);
            pnlChonDichVu.Controls.Add(lblSoLuong);
            pnlChonDichVu.Controls.Add(nudSoLuong);
            pnlChonDichVu.Controls.Add(btnThemMon);
            pnlChonDichVu.Controls.Add(btnGiamSL);
            pnlChonDichVu.Controls.Add(btnXoaMon);
            pnlChonDichVu.Dock = DockStyle.Top;
            pnlChonDichVu.Location = new Point(6, 22);
            pnlChonDichVu.Name = "pnlChonDichVu";
            pnlChonDichVu.Size = new Size(541, 76);
            pnlChonDichVu.TabIndex = 0;

            lblChonDichVu.AutoSize = true;
            lblChonDichVu.Location = new Point(6, 10);
            lblChonDichVu.Name = "lblChonDichVu";
            lblChonDichVu.Text = "Dịch vụ:";

            cboDichVu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDichVu.Location = new Point(56, 6);
            cboDichVu.Name = "cboDichVu";
            cboDichVu.Size = new Size(292, 23);
            cboDichVu.TabIndex = 0;

            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(354, 10);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Text = "SL:";

            nudSoLuong.Location = new Point(378, 6);
            nudSoLuong.Maximum = 100;
            nudSoLuong.Minimum = 1;
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(52, 23);
            nudSoLuong.TabIndex = 1;
            nudSoLuong.Value = 1;

            btnThemMon.Location = new Point(436, 5);
            btnThemMon.Name = "btnThemMon";
            btnThemMon.Size = new Size(96, 26);
            btnThemMon.TabIndex = 2;
            btnThemMon.Text = "Thêm món";
            btnThemMon.UseVisualStyleBackColor = true;
            btnThemMon.Click += btnThemMon_Click;

            btnGiamSL.Location = new Point(6, 40);
            btnGiamSL.Name = "btnGiamSL";
            btnGiamSL.Size = new Size(125, 28);
            btnGiamSL.TabIndex = 3;
            btnGiamSL.Text = "Giảm số lượng (-1)";
            btnGiamSL.UseVisualStyleBackColor = true;
            btnGiamSL.Click += btnGiamSL_Click;

            btnXoaMon.Location = new Point(140, 40);
            btnXoaMon.Name = "btnXoaMon";
            btnXoaMon.Size = new Size(120, 28);
            btnXoaMon.TabIndex = 4;
            btnXoaMon.Text = "Xóa món chọn";
            btnXoaMon.UseVisualStyleBackColor = true;
            btnXoaMon.Click += btnXoaMon_Click;

            // dgvDichVu
            dgvDichVu.AllowUserToAddRows = false;
            dgvDichVu.AllowUserToDeleteRows = false;
            dgvDichVu.AutoGenerateColumns = false;
            dgvDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDichVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDichVu.Columns.AddRange(new DataGridViewColumn[] { colMaDV, colTenDV, colLoaiDV, colSoLuong, colDonGia, colThanhTien });
            dgvDichVu.Dock = DockStyle.Fill;
            dgvDichVu.Location = new Point(6, 98);
            dgvDichVu.MultiSelect = false;
            dgvDichVu.Name = "dgvDichVu";
            dgvDichVu.ReadOnly = true;
            dgvDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDichVu.Size = new Size(541, 427);
            dgvDichVu.TabIndex = 1;

            colMaDV.DataPropertyName = "MaDV";
            colMaDV.FillWeight = 10F;
            colMaDV.HeaderText = "Mã";
            colMaDV.Name = "colMaDV";
            colMaDV.ReadOnly = true;

            colTenDV.DataPropertyName = "TenDV";
            colTenDV.FillWeight = 34F;
            colTenDV.HeaderText = "Tên dịch vụ / Món";
            colTenDV.Name = "colTenDV";
            colTenDV.ReadOnly = true;

            colLoaiDV.DataPropertyName = "LoaiDV";
            colLoaiDV.FillWeight = 18F;
            colLoaiDV.HeaderText = "Nhóm";
            colLoaiDV.Name = "colLoaiDV";
            colLoaiDV.ReadOnly = true;

            colSoLuong.DataPropertyName = "SoLuong";
            colSoLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoLuong.FillWeight = 10F;
            colSoLuong.HeaderText = "SL";
            colSoLuong.Name = "colSoLuong";
            colSoLuong.ReadOnly = true;

            colDonGia.DataPropertyName = "DonGia";
            colDonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDonGia.DefaultCellStyle.Format = "N0";
            colDonGia.FillWeight = 14F;
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;

            colThanhTien.DataPropertyName = "ThanhTien";
            colThanhTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colThanhTien.DefaultCellStyle.Format = "N0";
            colThanhTien.FillWeight = 14F;
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;

            // gbTamTinh
            gbTamTinh.Controls.Add(lblMaHD);
            gbTamTinh.Controls.Add(lblTienGioTamTinh);
            gbTamTinh.Controls.Add(lblTienDichVu);
            gbTamTinh.Controls.Add(lblTongTamTinh);
            gbTamTinh.Controls.Add(btnThanhToan);
            gbTamTinh.Dock = DockStyle.Bottom;
            gbTamTinh.Location = new Point(6, 525);
            gbTamTinh.Name = "gbTamTinh";
            gbTamTinh.Size = new Size(541, 145);
            gbTamTinh.TabIndex = 2;
            gbTamTinh.TabStop = false;
            gbTamTinh.Text = "Tạm tính Hóa đơn hiện tại";

            lblMaHD.AutoSize = true;
            lblMaHD.Location = new Point(12, 24);
            lblMaHD.Name = "lblMaHD";
            lblMaHD.Text = "Mã hóa đơn: --";

            lblTienGioTamTinh.AutoSize = true;
            lblTienGioTamTinh.Location = new Point(12, 50);
            lblTienGioTamTinh.Name = "lblTienGioTamTinh";
            lblTienGioTamTinh.Text = "Tiền giờ tạm tính: 0 đ";

            lblTienDichVu.AutoSize = true;
            lblTienDichVu.Location = new Point(12, 76);
            lblTienDichVu.Name = "lblTienDichVu";
            lblTienDichVu.Text = "Tiền dịch vụ: 0 đ";

            lblTongTamTinh.AutoSize = true;
            lblTongTamTinh.Font = new Font(Font, FontStyle.Bold);
            lblTongTamTinh.Location = new Point(12, 104);
            lblTongTamTinh.Name = "lblTongTamTinh";
            lblTongTamTinh.Text = "Tổng tạm tính: 0 đ";

            btnThanhToan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThanhToan.Font = new Font(Font, FontStyle.Bold);
            btnThanhToan.Location = new Point(365, 58);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(160, 48);
            btnThanhToan.TabIndex = 0;
            btnThanhToan.Text = "Thanh toán";
            btnThanhToan.UseVisualStyleBackColor = true;
            btnThanhToan.Click += btnThanhToan_Click;

            // tmrThoiGian
            tmrThoiGian.Enabled = true;
            tmrThoiGian.Interval = 1000;
            tmrThoiGian.Tick += tmrThoiGian_Tick;

            // errMain
            errMain.ContainerControl = this;

            // frmMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1224, 740);
            Controls.Add(tlpMain);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(1060, 640);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Bàn Bida & Dịch vụ Giải trí (Billiards Club)";
            Load += frmMain_Load;

            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            tlpMain.ResumeLayout(false);
            gbSoDoBan.ResumeLayout(false);
            pnlLocBan.ResumeLayout(false);
            pnlLocBan.PerformLayout();
            gbThaoTacBan.ResumeLayout(false);
            gbThaoTacBan.PerformLayout();
            gbDichVu.ResumeLayout(false);
            pnlChonDichVu.ResumeLayout(false);
            pnlChonDichVu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).EndInit();
            gbTamTinh.ResumeLayout(false);
            gbTamTinh.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errMain).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
