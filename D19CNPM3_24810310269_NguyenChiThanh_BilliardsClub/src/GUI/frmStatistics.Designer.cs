using System;
using System.Drawing;
using System.Windows.Forms;

namespace BilliardsClub.GUI
{
    partial class frmStatistics
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlFilter = null!;
        private Label lblTuNgay = null!;
        private DateTimePicker dtpTuNgay = null!;
        private Label lblDenNgay = null!;
        private DateTimePicker dtpDenNgay = null!;
        private Label lblLoaiBan = null!;
        private ComboBox cboLoaiBan = null!;
        private Button btnThongKe = null!;

        private TabControl tabThongKe = null!;
        private TabPage tpDoanhThuHieuSuat = null!;
        private TabPage tpDichVuTonKho = null!;

        // Tab 1 controls
        private TableLayoutPanel tlpTab1 = null!;
        private TableLayoutPanel tlpKpi = null!;
        private GroupBox gbKpiTongDT = null!;
        private Label lblKpiTongDT = null!;
        private Label lblKpiGiamGia = null!;
        private GroupBox gbKpiTienGio = null!;
        private Label lblKpiTienGio = null!;
        private Label lblKpiTyLeGio = null!;
        private GroupBox gbKpiDichVu = null!;
        private Label lblKpiDichVu = null!;
        private Label lblKpiTyLeDV = null!;
        private GroupBox gbKpiLuotKhach = null!;
        private Label lblKpiLuotKhach = null!;
        private Label lblKpiTrungBinh = null!;

        private TableLayoutPanel tlpCharts1 = null!;
        private GroupBox gbChartDoanhThu = null!;
        private Panel pnlChartDoanhThu = null!;
        private GroupBox gbChartTyTrong = null!;
        private Panel pnlChartTyTrong = null!;

        private TableLayoutPanel tlpGrids1 = null!;
        private GroupBox gbDoanhThuNgay = null!;
        private DataGridView dgvDoanhThuNgay = null!;
        private GroupBox gbHieuSuatBan = null!;
        private DataGridView dgvHieuSuatBan = null!;

        // Tab 2 controls
        private TableLayoutPanel tlpTab2 = null!;
        private TableLayoutPanel tlpTopCharts = null!;
        private GroupBox gbTopDichVu = null!;
        private TableLayoutPanel tlpTopDichVu = null!;
        private Panel pnlChartTopDV = null!;
        private DataGridView dgvTopDichVu = null!;
        private GroupBox gbKhungGio = null!;
        private Panel pnlChartKhungGio = null!;
        private Label lblKhungGioCaoDiem = null!;

        private GroupBox gbCanhBaoTonKho = null!;
        private Panel pnlCanhBaoHeader = null!;
        private Label lblTongCanhBao = null!;
        private Button btnXuatCsv = null!;
        private DataGridView dgvCanhBaoTonKho = null!;

        private ErrorProvider errStats = null!;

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
            pnlFilter = new Panel();
            lblTuNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpDenNgay = new DateTimePicker();
            lblLoaiBan = new Label();
            cboLoaiBan = new ComboBox();
            btnThongKe = new Button();

            tabThongKe = new TabControl();
            tpDoanhThuHieuSuat = new TabPage();
            tpDichVuTonKho = new TabPage();

            tlpTab1 = new TableLayoutPanel();
            tlpKpi = new TableLayoutPanel();
            gbKpiTongDT = new GroupBox();
            lblKpiTongDT = new Label();
            lblKpiGiamGia = new Label();
            gbKpiTienGio = new GroupBox();
            lblKpiTienGio = new Label();
            lblKpiTyLeGio = new Label();
            gbKpiDichVu = new GroupBox();
            lblKpiDichVu = new Label();
            lblKpiTyLeDV = new Label();
            gbKpiLuotKhach = new GroupBox();
            lblKpiLuotKhach = new Label();
            lblKpiTrungBinh = new Label();

            tlpCharts1 = new TableLayoutPanel();
            gbChartDoanhThu = new GroupBox();
            pnlChartDoanhThu = new Panel();
            gbChartTyTrong = new GroupBox();
            pnlChartTyTrong = new Panel();

            tlpGrids1 = new TableLayoutPanel();
            gbDoanhThuNgay = new GroupBox();
            dgvDoanhThuNgay = new DataGridView();
            gbHieuSuatBan = new GroupBox();
            dgvHieuSuatBan = new DataGridView();

            tlpTab2 = new TableLayoutPanel();
            tlpTopCharts = new TableLayoutPanel();
            gbTopDichVu = new GroupBox();
            tlpTopDichVu = new TableLayoutPanel();
            pnlChartTopDV = new Panel();
            dgvTopDichVu = new DataGridView();
            gbKhungGio = new GroupBox();
            pnlChartKhungGio = new Panel();
            lblKhungGioCaoDiem = new Label();

            gbCanhBaoTonKho = new GroupBox();
            pnlCanhBaoHeader = new Panel();
            lblTongCanhBao = new Label();
            btnXuatCsv = new Button();
            dgvCanhBaoTonKho = new DataGridView();

            errStats = new ErrorProvider(components);

            pnlFilter.SuspendLayout();
            tabThongKe.SuspendLayout();
            tpDoanhThuHieuSuat.SuspendLayout();
            tpDichVuTonKho.SuspendLayout();
            tlpTab1.SuspendLayout();
            tlpKpi.SuspendLayout();
            gbKpiTongDT.SuspendLayout();
            gbKpiTienGio.SuspendLayout();
            gbKpiDichVu.SuspendLayout();
            gbKpiLuotKhach.SuspendLayout();
            tlpCharts1.SuspendLayout();
            gbChartDoanhThu.SuspendLayout();
            gbChartTyTrong.SuspendLayout();
            tlpGrids1.SuspendLayout();
            gbDoanhThuNgay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThuNgay).BeginInit();
            gbHieuSuatBan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHieuSuatBan).BeginInit();
            tlpTab2.SuspendLayout();
            tlpTopCharts.SuspendLayout();
            gbTopDichVu.SuspendLayout();
            tlpTopDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopDichVu).BeginInit();
            gbKhungGio.SuspendLayout();
            gbCanhBaoTonKho.SuspendLayout();
            pnlCanhBaoHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCanhBaoTonKho).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errStats).BeginInit();
            SuspendLayout();

            // pnlFilter
            pnlFilter.Controls.Add(lblTuNgay);
            pnlFilter.Controls.Add(dtpTuNgay);
            pnlFilter.Controls.Add(lblDenNgay);
            pnlFilter.Controls.Add(dtpDenNgay);
            pnlFilter.Controls.Add(lblLoaiBan);
            pnlFilter.Controls.Add(cboLoaiBan);
            pnlFilter.Controls.Add(btnThongKe);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Height = 44;

            lblTuNgay.AutoSize = true;
            lblTuNgay.Location = new Point(12, 14);
            lblTuNgay.Text = "Từ ngày:";

            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(74, 10);
            dtpTuNgay.Size = new Size(120, 23);

            lblDenNgay.AutoSize = true;
            lblDenNgay.Location = new Point(210, 14);
            lblDenNgay.Text = "Đến ngày:";

            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(280, 10);
            dtpDenNgay.Size = new Size(120, 23);

            lblLoaiBan.AutoSize = true;
            lblLoaiBan.Location = new Point(420, 14);
            lblLoaiBan.Text = "Loại bàn:";

            cboLoaiBan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiBan.Location = new Point(482, 10);
            cboLoaiBan.Size = new Size(155, 23);

            btnThongKe.Location = new Point(655, 9);
            btnThongKe.Size = new Size(115, 26);
            btnThongKe.Text = "Thống kê";
            btnThongKe.UseVisualStyleBackColor = true;
            btnThongKe.Click += btnThongKe_Click;

            // tabThongKe
            tabThongKe.Controls.Add(tpDoanhThuHieuSuat);
            tabThongKe.Controls.Add(tpDichVuTonKho);
            tabThongKe.Dock = DockStyle.Fill;
            tabThongKe.SelectedIndex = 0;

            // ================= TAB 1 =================
            tpDoanhThuHieuSuat.Controls.Add(tlpTab1);
            tpDoanhThuHieuSuat.Padding = new Padding(6);
            tpDoanhThuHieuSuat.Text = "Cơ cấu Doanh thu && Hiệu suất Bàn";
            tpDoanhThuHieuSuat.UseVisualStyleBackColor = true;

            tlpTab1.ColumnCount = 1;
            tlpTab1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTab1.RowCount = 3;
            tlpTab1.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            tlpTab1.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
            tlpTab1.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));
            tlpTab1.Controls.Add(tlpKpi, 0, 0);
            tlpTab1.Controls.Add(tlpCharts1, 0, 1);
            tlpTab1.Controls.Add(tlpGrids1, 0, 2);
            tlpTab1.Dock = DockStyle.Fill;

            // KPI row
            tlpKpi.ColumnCount = 4;
            for (int i = 0; i < 4; i++) tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.RowCount = 1;
            tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKpi.Controls.Add(gbKpiTongDT, 0, 0);
            tlpKpi.Controls.Add(gbKpiTienGio, 1, 0);
            tlpKpi.Controls.Add(gbKpiDichVu, 2, 0);
            tlpKpi.Controls.Add(gbKpiLuotKhach, 3, 0);
            tlpKpi.Dock = DockStyle.Fill;

            SetupKpiBox(gbKpiTongDT, lblKpiTongDT, lblKpiGiamGia, "TỔNG DOANH THU");
            SetupKpiBox(gbKpiTienGio, lblKpiTienGio, lblKpiTyLeGio, "DOANH THU TIỀN GIỜ");
            SetupKpiBox(gbKpiDichVu, lblKpiDichVu, lblKpiTyLeDV, "DOANH THU DỊCH VỤ");
            SetupKpiBox(gbKpiLuotKhach, lblKpiLuotKhach, lblKpiTrungBinh, "SỐ LƯỢT KHÁCH (HÓA ĐƠN)");

            // Charts 1 row
            tlpCharts1.ColumnCount = 2;
            tlpCharts1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tlpCharts1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpCharts1.RowCount = 1;
            tlpCharts1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCharts1.Controls.Add(gbChartDoanhThu, 0, 0);
            tlpCharts1.Controls.Add(gbChartTyTrong, 1, 0);
            tlpCharts1.Dock = DockStyle.Fill;

            gbChartDoanhThu.Controls.Add(pnlChartDoanhThu);
            gbChartDoanhThu.Dock = DockStyle.Fill;
            gbChartDoanhThu.Padding = new Padding(4);
            gbChartDoanhThu.Text = "Biểu đồ Doanh thu theo ngày (Tiền giờ vs. Dịch vụ)";
            pnlChartDoanhThu.Dock = DockStyle.Fill;

            gbChartTyTrong.Controls.Add(pnlChartTyTrong);
            gbChartTyTrong.Dock = DockStyle.Fill;
            gbChartTyTrong.Padding = new Padding(4);
            gbChartTyTrong.Text = "Tỷ trọng Cơ cấu Doanh thu";
            pnlChartTyTrong.Dock = DockStyle.Fill;

            // Grids 1 row
            tlpGrids1.ColumnCount = 2;
            tlpGrids1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            tlpGrids1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            tlpGrids1.RowCount = 1;
            tlpGrids1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGrids1.Controls.Add(gbDoanhThuNgay, 0, 0);
            tlpGrids1.Controls.Add(gbHieuSuatBan, 1, 0);
            tlpGrids1.Dock = DockStyle.Fill;

            gbDoanhThuNgay.Controls.Add(dgvDoanhThuNgay);
            gbDoanhThuNgay.Dock = DockStyle.Fill;
            gbDoanhThuNgay.Padding = new Padding(4);
            gbDoanhThuNgay.Text = "Doanh thu chi tiết theo ngày";
            ConfigureReadOnlyGrid(dgvDoanhThuNgay);

            gbHieuSuatBan.Controls.Add(dgvHieuSuatBan);
            gbHieuSuatBan.Dock = DockStyle.Fill;
            gbHieuSuatBan.Padding = new Padding(4);
            gbHieuSuatBan.Text = "Hiệu suất khai thác từng Bàn Bida";
            ConfigureReadOnlyGrid(dgvHieuSuatBan);

            // ================= TAB 2 =================
            tpDichVuTonKho.Controls.Add(tlpTab2);
            tpDichVuTonKho.Padding = new Padding(6);
            tpDichVuTonKho.Text = "Khung Giờ, Top Dịch vụ && Cảnh báo Tồn kho";
            tpDichVuTonKho.UseVisualStyleBackColor = true;

            tlpTab2.ColumnCount = 1;
            tlpTab2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTab2.RowCount = 2;
            tlpTab2.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
            tlpTab2.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
            tlpTab2.Controls.Add(tlpTopCharts, 0, 0);
            tlpTab2.Controls.Add(gbCanhBaoTonKho, 0, 1);
            tlpTab2.Dock = DockStyle.Fill;

            tlpTopCharts.ColumnCount = 2;
            tlpTopCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpTopCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpTopCharts.RowCount = 1;
            tlpTopCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTopCharts.Controls.Add(gbTopDichVu, 0, 0);
            tlpTopCharts.Controls.Add(gbKhungGio, 1, 0);
            tlpTopCharts.Dock = DockStyle.Fill;

            gbTopDichVu.Controls.Add(tlpTopDichVu);
            gbTopDichVu.Dock = DockStyle.Fill;
            gbTopDichVu.Padding = new Padding(4);
            gbTopDichVu.Text = "Top 5 Dịch vụ bán chạy nhất (Số lượng && Doanh thu)";

            tlpTopDichVu.ColumnCount = 1;
            tlpTopDichVu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTopDichVu.RowCount = 2;
            tlpTopDichVu.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
            tlpTopDichVu.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));
            tlpTopDichVu.Controls.Add(pnlChartTopDV, 0, 0);
            tlpTopDichVu.Controls.Add(dgvTopDichVu, 0, 1);
            tlpTopDichVu.Dock = DockStyle.Fill;
            pnlChartTopDV.Dock = DockStyle.Fill;
            ConfigureReadOnlyGrid(dgvTopDichVu);

            gbKhungGio.Controls.Add(pnlChartKhungGio);
            gbKhungGio.Controls.Add(lblKhungGioCaoDiem);
            gbKhungGio.Dock = DockStyle.Fill;
            gbKhungGio.Padding = new Padding(4);
            gbKhungGio.Text = "Phân bổ lượt khách theo Khung giờ (Sáng / Chiều / Tối)";
            pnlChartKhungGio.Dock = DockStyle.Fill;
            lblKhungGioCaoDiem.Dock = DockStyle.Bottom;
            lblKhungGioCaoDiem.Height = 24;
            lblKhungGioCaoDiem.Text = "Khung giờ cao điểm: --";
            lblKhungGioCaoDiem.TextAlign = ContentAlignment.MiddleLeft;

            // Cảnh báo tồn kho
            gbCanhBaoTonKho.Controls.Add(dgvCanhBaoTonKho);
            gbCanhBaoTonKho.Controls.Add(pnlCanhBaoHeader);
            gbCanhBaoTonKho.Dock = DockStyle.Fill;
            gbCanhBaoTonKho.Padding = new Padding(6);
            gbCanhBaoTonKho.Text = "Danh sách cảnh báo sắp hết hàng (Đồ ăn && Đồ uống có Tồn kho <= 10)";

            pnlCanhBaoHeader.Controls.Add(lblTongCanhBao);
            pnlCanhBaoHeader.Controls.Add(btnXuatCsv);
            pnlCanhBaoHeader.Dock = DockStyle.Top;
            pnlCanhBaoHeader.Height = 36;

            lblTongCanhBao.AutoSize = true;
            lblTongCanhBao.Font = new Font(Font, FontStyle.Bold);
            lblTongCanhBao.Location = new Point(4, 9);
            lblTongCanhBao.Text = "Số mặt hàng dưới định mức: 0";

            btnXuatCsv.Dock = DockStyle.Right;
            btnXuatCsv.Width = 225;
            btnXuatCsv.Text = "Xuất báo cáo nhập hàng (CSV)";
            btnXuatCsv.UseVisualStyleBackColor = true;
            btnXuatCsv.Click += btnXuatCsv_Click;

            ConfigureReadOnlyGrid(dgvCanhBaoTonKho);
            dgvCanhBaoTonKho.CellFormatting += dgvCanhBaoTonKho_CellFormatting;

            errStats.ContainerControl = this;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 720);
            Controls.Add(tabThongKe);
            Controls.Add(pnlFilter);
            MinimumSize = new Size(1020, 640);
            Name = "frmStatistics";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Báo cáo & Thống kê Vận hành - Billiards Club";
            Load += frmStatistics_Load;

            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            tabThongKe.ResumeLayout(false);
            tpDoanhThuHieuSuat.ResumeLayout(false);
            tpDichVuTonKho.ResumeLayout(false);
            tlpTab1.ResumeLayout(false);
            tlpKpi.ResumeLayout(false);
            gbKpiTongDT.ResumeLayout(false);
            gbKpiTongDT.PerformLayout();
            gbKpiTienGio.ResumeLayout(false);
            gbKpiTienGio.PerformLayout();
            gbKpiDichVu.ResumeLayout(false);
            gbKpiDichVu.PerformLayout();
            gbKpiLuotKhach.ResumeLayout(false);
            gbKpiLuotKhach.PerformLayout();
            tlpCharts1.ResumeLayout(false);
            gbChartDoanhThu.ResumeLayout(false);
            gbChartDoanhThu.PerformLayout();
            gbChartTyTrong.ResumeLayout(false);
            gbChartTyTrong.PerformLayout();
            tlpGrids1.ResumeLayout(false);
            gbDoanhThuNgay.ResumeLayout(false);
            gbDoanhThuNgay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThuNgay).EndInit();
            gbHieuSuatBan.ResumeLayout(false);
            gbHieuSuatBan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHieuSuatBan).EndInit();
            tlpTab2.ResumeLayout(false);
            tlpTopCharts.ResumeLayout(false);
            gbTopDichVu.ResumeLayout(false);
            gbTopDichVu.PerformLayout();
            tlpTopDichVu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTopDichVu).EndInit();
            gbKhungGio.ResumeLayout(false);
            gbKhungGio.PerformLayout();
            gbCanhBaoTonKho.ResumeLayout(false);
            gbCanhBaoTonKho.PerformLayout();
            pnlCanhBaoHeader.ResumeLayout(false);
            pnlCanhBaoHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCanhBaoTonKho).EndInit();
            ((System.ComponentModel.ISupportInitialize)errStats).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void SetupKpiBox(GroupBox box, Label mainLabel, Label subLabel, string title)
        {
            box.Dock = DockStyle.Fill;
            box.Text = title;

            mainLabel.AutoSize = true;
            mainLabel.Font = new Font(Font.FontFamily, 13F, FontStyle.Bold);
            mainLabel.Location = new Point(12, 24);
            mainLabel.Text = "0 đ";

            subLabel.AutoSize = true;
            subLabel.Location = new Point(12, 50);
            subLabel.Text = "--";

            box.Controls.Add(mainLabel);
            box.Controls.Add(subLabel);
        }

        private static void ConfigureReadOnlyGrid(DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AutoGenerateColumns = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.Dock = DockStyle.Fill;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
    }
}
