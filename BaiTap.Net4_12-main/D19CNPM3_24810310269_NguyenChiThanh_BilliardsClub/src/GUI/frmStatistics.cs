using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmStatistics : Form
    {
        private readonly ThongKeBUS _tkBus = new ThongKeBUS();
        private Chart _chartDoanhThu = null!;
        private Chart _chartTyTrong = null!;
        private Chart _chartTopDV = null!;
        private Chart _chartKhungGio = null!;

        private List<CanhBaoTonKhoDTO> _canhBaoList = new List<CanhBaoTonKhoDTO>();

        public frmStatistics()
        {
            InitializeComponent();
            InitializeGridColumns();
            InitializeCharts();
        }

        private void InitializeGridColumns()
        {
            // Bảng Doanh thu theo ngày
            dgvDoanhThuNgay.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "Ngay", HeaderText = "Ngày", FillWeight = 22, DefaultCellStyle = { Format = "dd/MM/yyyy" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoHoaDon", HeaderText = "Số HĐ", FillWeight = 14, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TienGio", HeaderText = "Tiền giờ", FillWeight = 22, DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TienDichVu", HeaderText = "Dịch vụ", FillWeight = 20, DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TongDoanhThu", HeaderText = "Tổng thu", FillWeight = 22, DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } }
            });

            // Bảng Hiệu suất từng bàn
            dgvHieuSuatBan.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "MaBan", HeaderText = "Mã", FillWeight = 9, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenBan", HeaderText = "Tên bàn", FillWeight = 24 },
                new DataGridViewTextBoxColumn { DataPropertyName = "LoaiBan", HeaderText = "Loại bàn", FillWeight = 20 },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoLuotMo", HeaderText = "Lượt", FillWeight = 10, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TongGioChoi", HeaderText = "Tổng giờ", FillWeight = 15, DefaultCellStyle = { Format = "N1", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TongDoanhThu", HeaderText = "Doanh thu", FillWeight = 22, DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } }
            });

            // Bảng Top 5 dịch vụ
            dgvTopDichVu.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "TenDV", HeaderText = "Tên dịch vụ", FillWeight = 42 },
                new DataGridViewTextBoxColumn { DataPropertyName = "LoaiDV", HeaderText = "Nhóm", FillWeight = 20 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TongSoLuong", HeaderText = "SL bán", FillWeight = 15, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TongDoanhThu", HeaderText = "Doanh thu", FillWeight = 23, DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } }
            });

            // Bảng Cảnh báo tồn kho
            dgvCanhBaoTonKho.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "MaDV", HeaderText = "Mã DV", FillWeight = 10, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenDV", HeaderText = "Tên dịch vụ / Mặt hàng", FillWeight = 28 },
                new DataGridViewTextBoxColumn { DataPropertyName = "LoaiDV", HeaderText = "Nhóm hàng", FillWeight = 14 },
                new DataGridViewTextBoxColumn { DataPropertyName = "DonGia", HeaderText = "Đơn giá", FillWeight = 14, DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TonKho", Name = "colTonKho", HeaderText = "Tồn kho hiện tại", FillWeight = 12, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } },
                new DataGridViewTextBoxColumn { DataPropertyName = "DinhMucToiThieu", HeaderText = "Định mức tối thiểu", FillWeight = 12, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TrangThaiCanhBao", HeaderText = "Trạng thái cảnh báo", FillWeight = 24 }
            });
        }

        private void InitializeCharts()
        {
            _chartDoanhThu = CreateBaseChart("AreaMain");
            _chartDoanhThu.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
            _chartDoanhThu.ChartAreas[0].AxisX.Interval = 1;
            _chartDoanhThu.ChartAreas[0].AxisX.IsMarginVisible = true;
            pnlChartDoanhThu.Controls.Add(_chartDoanhThu);

            _chartTyTrong = CreateBaseChart("AreaPie");
            pnlChartTyTrong.Controls.Add(_chartTyTrong);

            _chartTopDV = CreateBaseChart("AreaTopDV");
            _chartTopDV.ChartAreas[0].AxisX.Interval = 1;
            _chartTopDV.ChartAreas[0].AxisX.IsMarginVisible = true;
            pnlChartTopDV.Controls.Add(_chartTopDV);

            _chartKhungGio = CreateBaseChart("AreaKhungGio");
            _chartKhungGio.ChartAreas[0].AxisX.Interval = 1;
            _chartKhungGio.ChartAreas[0].AxisX.IsMarginVisible = true;
            pnlChartKhungGio.Controls.Add(_chartKhungGio);
        }

        private static Chart CreateBaseChart(string areaName)
        {
            var chart = new Chart { Dock = DockStyle.Fill };
            var area = new ChartArea(areaName);
            area.AxisX.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            chart.ChartAreas.Add(area);
            chart.Legends.Add(new Legend("MainLegend") { Docking = Docking.Top });
            return chart;
        }

        private void frmStatistics_Load(object? sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-6);
            dtpDenNgay.Value = DateTime.Today;

            cboLoaiBan.Items.Clear();
            cboLoaiBan.Items.AddRange(new object[] { "Tất cả", "Pool (Lỗ)", "Carom (Phăng)", "Snooker" });
            cboLoaiBan.SelectedIndex = 0;

            LoadAllStatistics();
        }

        public void SelectTab(int index)
        {
            if (index >= 0 && index < tabThongKe.TabCount)
            {
                tabThongKe.SelectedIndex = index;
            }
        }

        private void btnThongKe_Click(object? sender, EventArgs e) => LoadAllStatistics();

        private void LoadAllStatistics()
        {
            errStats.Clear();
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;
            if (tuNgay > denNgay)
            {
                errStats.SetError(dtpTuNgay, "Từ ngày không được lớn hơn Đến ngày.");
                MessageBox.Show("Từ ngày không được lớn hơn Đến ngày.", "Lỗi lọc ngày", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? loaiBan = cboLoaiBan.SelectedIndex <= 0 ? null : cboLoaiBan.SelectedItem?.ToString();

            try
            {
                var tongQuan = _tkBus.LayTongQuan(tuNgay, denNgay, loaiBan);
                var theoNgay = _tkBus.LayDoanhThuTheoNgay(tuNgay, denNgay, loaiBan);
                var hieuSuatBan = _tkBus.LayHieuSuatTheoBan(tuNgay, denNgay, loaiBan);
                var khungGio = _tkBus.LayThongKeKhungGio(tuNgay, denNgay, loaiBan);
                var topDV = _tkBus.LayTop5DichVu(tuNgay, denNgay, loaiBan);
                _canhBaoList = _tkBus.LayCanhBaoTonKho(10);

                BindKpis(tongQuan);
                BindDoanhThuChart(theoNgay);
                BindTyTrongChart(tongQuan);
                dgvDoanhThuNgay.DataSource = theoNgay;
                dgvHieuSuatBan.DataSource = hieuSuatBan;

                BindTopDichVu(topDV);
                BindKhungGio(khungGio);
                BindCanhBaoTonKho();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải báo cáo thống kê: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindKpis(ThongKeTongQuanDTO kpi)
        {
            lblKpiTongDT.Text = $"{kpi.TongDoanhThu:N0} đ";
            lblKpiGiamGia.Text = $"Tổng giảm giá: {kpi.TongGiamGia:N0} đ";

            decimal tongTruocGiam = kpi.TongTienGio + kpi.TongTienDichVu;
            double tyLeGio = tongTruocGiam > 0 ? (double)(kpi.TongTienGio * 100m / tongTruocGiam) : 0;
            double tyLeDV = tongTruocGiam > 0 ? (double)(kpi.TongTienDichVu * 100m / tongTruocGiam) : 0;

            lblKpiTienGio.Text = $"{kpi.TongTienGio:N0} đ";
            lblKpiTyLeGio.Text = $"Chiếm {tyLeGio:N1}% tổng thu";

            lblKpiDichVu.Text = $"{kpi.TongTienDichVu:N0} đ";
            lblKpiTyLeDV.Text = $"Chiếm {tyLeDV:N1}% tổng thu";

            lblKpiLuotKhach.Text = $"{kpi.SoLuotKhach} Hóa đơn";
            decimal tb = kpi.SoLuotKhach > 0 ? kpi.TongDoanhThu / kpi.SoLuotKhach : 0;
            lblKpiTrungBinh.Text = $"Trung bình: {tb:N0} đ/HĐ";
        }

        private void BindDoanhThuChart(List<DoanhThuNgayDTO> data)
        {
            _chartDoanhThu.Series.Clear();
            var sGio = new Series("Tiền giờ chơi") { ChartType = SeriesChartType.StackedColumn, IsValueShownAsLabel = false };
            var sDV = new Series("Tiền dịch vụ") { ChartType = SeriesChartType.StackedColumn, IsValueShownAsLabel = false };

            for (int i = 0; i < data.Count; i++)
            {
                string label = data[i].Ngay.ToString("dd/MM");
                int p1 = sGio.Points.AddXY(i + 1, (double)data[i].TienGio);
                sGio.Points[p1].AxisLabel = label;

                int p2 = sDV.Points.AddXY(i + 1, (double)data[i].TienDichVu);
                sDV.Points[p2].AxisLabel = label;
            }

            _chartDoanhThu.Series.Add(sGio);
            _chartDoanhThu.Series.Add(sDV);
        }

        private void BindTyTrongChart(ThongKeTongQuanDTO kpi)
        {
            _chartTyTrong.Series.Clear();
            var sPie = new Series("Tỷ trọng")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true
            };

            if (kpi.TongTienGio > 0 || kpi.TongTienDichVu > 0)
            {
                int idx1 = sPie.Points.AddXY("Tiền giờ chơi", (double)kpi.TongTienGio);
                sPie.Points[idx1].Label = "Tiền giờ (#PERCENT{P1})";
                sPie.Points[idx1].LegendText = $"Tiền giờ ({kpi.TongTienGio:N0} đ)";

                int idx2 = sPie.Points.AddXY("Tiền dịch vụ", (double)kpi.TongTienDichVu);
                sPie.Points[idx2].Label = "Dịch vụ (#PERCENT{P1})";
                sPie.Points[idx2].LegendText = $"Dịch vụ ({kpi.TongTienDichVu:N0} đ)";
            }

            _chartTyTrong.Series.Add(sPie);
        }

        private void BindTopDichVu(List<TopDichVuDTO> topList)
        {
            dgvTopDichVu.DataSource = topList;
            _chartTopDV.Series.Clear();
            var s = new Series("Số lượng bán")
            {
                ChartType = SeriesChartType.Bar,
                IsValueShownAsLabel = true
            };

            var reversed = topList.AsEnumerable().Reverse().ToList();
            for (int i = 0; i < reversed.Count; i++)
            {
                int idx = s.Points.AddXY(i + 1, reversed[i].TongSoLuong);
                s.Points[idx].AxisLabel = reversed[i].TenDV;
            }
            _chartTopDV.Series.Add(s);
        }

        private void BindKhungGio(List<KhungGioDTO> khungGioList)
        {
            _chartKhungGio.Series.Clear();
            var s = new Series("Số lượt mở bàn")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };

            KhungGioDTO? peak = null;
            for (int i = 0; i < khungGioList.Count; i++)
            {
                var kg = khungGioList[i];
                int idx = s.Points.AddXY(i + 1, kg.SoLuotMo);
                s.Points[idx].AxisLabel = kg.KhungGio;
                if (peak == null || kg.SoLuotMo > peak.SoLuotMo)
                {
                    peak = kg;
                }
            }
            _chartKhungGio.Series.Add(s);

            lblKhungGioCaoDiem.Text = peak != null && peak.SoLuotMo > 0
                ? $"Khung giờ đông khách nhất: {peak.KhungGio} ({peak.SoLuotMo} lượt - Doanh thu {peak.DoanhThu:N0} đ)"
                : "Chưa có dữ liệu khung giờ trong khoảng thời gian đã chọn.";
        }

        private void BindCanhBaoTonKho()
        {
            dgvCanhBaoTonKho.DataSource = _canhBaoList;
            dgvCanhBaoTonKho.ClearSelection();
            lblTongCanhBao.Text = $"Số mặt hàng Đồ ăn / Đồ uống có Tồn kho <= 10: {_canhBaoList.Count} mặt hàng";
        }

        private void dgvCanhBaoTonKho_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvCanhBaoTonKho.Rows.Count) return;

            if (dgvCanhBaoTonKho.Rows[e.RowIndex].DataBoundItem is CanhBaoTonKhoDTO item && item.TonKho <= 10)
            {
                e.CellStyle!.BackColor = Color.IndianRed;
                e.CellStyle.ForeColor = Color.White;
                e.CellStyle.SelectionBackColor = Color.DarkRed;
                e.CellStyle.SelectionForeColor = Color.White;
            }
        }

        private void btnXuatCsv_Click(object? sender, EventArgs e)
        {
            if (_canhBaoList.Count == 0)
            {
                MessageBox.Show("Hiện không có mặt hàng nào dưới định mức tồn kho cần xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Title = "Xuất báo cáo nhập hàng (CSV)",
                Filter = "CSV File (*.csv)|*.csv",
                FileName = $"BaoCaoNhapHang_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _tkBus.XuatCsvCanhBaoNhapHang(sfd.FileName, _canhBaoList);
                MessageBox.Show($"Đã xuất báo cáo nhập hàng thành công tại:\n{sfd.FileName}",
                    "Xuất CSV thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xuất CSV: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
