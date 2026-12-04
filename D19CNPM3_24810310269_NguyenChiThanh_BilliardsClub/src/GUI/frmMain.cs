using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmMain : Form
    {
        private readonly BanBidaBUS _banBus = new BanBidaBUS();
        private readonly MenuDichVuBUS _menuBus = new MenuDichVuBUS();
        private readonly HoaDonBUS _hdBus = new HoaDonBUS();

        private readonly Dictionary<int, Button> _banButtons = new Dictionary<int, Button>();
        private Dictionary<int, DateTime> _openStartTimes = new Dictionary<int, DateTime>();

        private BanBidaDTO? _selectedBan;
        private HoaDonDTO? _currentHoaDon;
        private DataTable? _dtChiTietHoaDon;

        private static readonly Color ColorTrong = ColorTranslator.FromHtml("#28A745");
        private static readonly Color ColorDangChoi = ColorTranslator.FromHtml("#DC3545");
        private static readonly Color ColorBaoTri = ColorTranslator.FromHtml("#6C757D");

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object? sender, EventArgs e)
        {
            cboLocLoaiBan.Items.Clear();
            cboLocLoaiBan.Items.AddRange(new object[] { "Tất cả", "Pool (Lỗ)", "Carom (Phăng)", "Snooker" });
            cboLocLoaiBan.SelectedIndex = 0;

            LoadMenuDichVu();
            LoadSoDoBan();
            UpdateClock();
        }

        public void LoadMenuDichVu()
        {
            try
            {
                var list = _menuBus.LayDanhSachMenu();
                cboDichVu.DataSource = null;
                cboDichVu.DataSource = list;
                cboDichVu.DisplayMember = "HienThiCombo";
                cboDichVu.ValueMember = "MaDV";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh mục dịch vụ: {ex.Message}", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadSoDoBan(int? maBanUuTienChon = null)
        {
            try
            {
                string? filter = cboLocLoaiBan.SelectedIndex <= 0 ? null : cboLocLoaiBan.SelectedItem?.ToString();
                var danhSachBan = _banBus.LayTatCaBan(filter);
                _openStartTimes = _hdBus.LayThoiGianMoBanDangChoi();

                flpBanBida.SuspendLayout();
                flpBanBida.Controls.Clear();
                _banButtons.Clear();

                int countTrong = 0, countDangChoi = 0, countBaoTri = 0;

                foreach (var ban in danhSachBan)
                {
                    if (ban.TrangThai == "Trống") countTrong++;
                    else if (ban.TrangThai == "Đang chơi") countDangChoi++;
                    else countBaoTri++;

                    var btn = new Button
                    {
                        Width = 154,
                        Height = 96,
                        Margin = new Padding(5),
                        Tag = ban,
                        Cursor = Cursors.Hand,
                        UseCompatibleTextRendering = true,
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    ApplyBanButtonAppearance(btn, ban);
                    btn.Click += BtnBan_Click;

                    flpBanBida.Controls.Add(btn);
                    _banButtons[ban.MaBan] = btn;
                }
                flpBanBida.ResumeLayout();

                sslThongKeBan.Text = $"Tổng bàn: {danhSachBan.Count} | Trống: {countTrong} | Đang chơi: {countDangChoi} | Bảo trì: {countBaoTri}";
                LoadDanhSachBanChuyen();

                int? targetId = maBanUuTienChon ?? _selectedBan?.MaBan;
                BanBidaDTO? toSelect = null;
                if (targetId.HasValue)
                {
                    toSelect = danhSachBan.Find(b => b.MaBan == targetId.Value);
                }
                toSelect ??= danhSachBan.Count > 0 ? danhSachBan[0] : null;

                if (toSelect != null)
                {
                    SelectBan(toSelect);
                }
                else
                {
                    ClearBanSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể kết nối CSDL BilliardsDB:\n{ex.Message}", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyBanButtonAppearance(Button btn, BanBidaDTO ban)
        {
            bool isSelected = _selectedBan != null && _selectedBan.MaBan == ban.MaBan;
            string mark = isSelected ? "▶ " : string.Empty;

            if (ban.TrangThai == "Đang chơi")
            {
                btn.BackColor = ColorDangChoi;
                btn.ForeColor = Color.White;
                string elapsedText = "00:00:00";
                if (_openStartTimes.TryGetValue(ban.MaBan, out DateTime start))
                {
                    TimeSpan span = DateTime.Now - start;
                    if (span.TotalSeconds < 0) span = TimeSpan.Zero;
                    elapsedText = $"{(int)span.TotalHours:D2}:{span.Minutes:D2}:{span.Seconds:D2}";
                }
                btn.Text = $"{mark}{ban.TenBan}{Environment.NewLine}{ban.LoaiBan} ({ban.GiaTheoGio / 1000:0.#}k/h){Environment.NewLine}Đang chơi: {elapsedText}";
            }
            else if (ban.TrangThai == "Bảo trì")
            {
                btn.BackColor = ColorBaoTri;
                btn.ForeColor = Color.White;
                btn.Text = $"{mark}{ban.TenBan}{Environment.NewLine}{ban.LoaiBan} ({ban.GiaTheoGio / 1000:0.#}k/h){Environment.NewLine}[Bảo trì]";
            }
            else
            {
                btn.BackColor = ColorTrong;
                btn.ForeColor = Color.White;
                btn.Text = $"{mark}{ban.TenBan}{Environment.NewLine}{ban.LoaiBan} ({ban.GiaTheoGio / 1000:0.#}k/h){Environment.NewLine}Trống";
            }
        }

        private void RefreshAllButtonTexts()
        {
            foreach (var kv in _banButtons)
            {
                if (kv.Value.Tag is BanBidaDTO ban)
                {
                    ApplyBanButtonAppearance(kv.Value, ban);
                }
            }
        }

        private void LoadDanhSachBanChuyen()
        {
            var banTrong = _banBus.LayBanTrong();
            cboBanChuyen.DataSource = null;
            cboBanChuyen.DataSource = banTrong;
            cboBanChuyen.DisplayMember = "TenBan";
            cboBanChuyen.ValueMember = "MaBan";
        }

        private void BtnBan_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is BanBidaDTO ban)
            {
                SelectBan(ban);
            }
        }

        public void SelectBan(BanBidaDTO ban)
        {
            errMain.Clear();
            _selectedBan = ban;
            RefreshAllButtonTexts();

            lblBanDangChon.Text = $"Bàn đang chọn: {ban.TenBan}";
            lblLoaiVaGia.Text = $"Loại bàn: {ban.LoaiBan} | Giá giờ: {ban.GiaTheoGio:N0} đ/giờ";
            lblTrangThaiBan.Text = $"Trạng thái: {ban.TrangThai}";

            bool isTrong = ban.TrangThai == "Trống";
            bool isDangChoi = ban.TrangThai == "Đang chơi";
            bool isBaoTri = ban.TrangThai == "Bảo trì";

            btnMoBan.Enabled = isTrong;
            btnBaoTri.Enabled = !isDangChoi;
            btnBaoTri.Text = isBaoTri ? "Khôi phục bàn" : "Bảo trì";

            cboBanChuyen.Enabled = isDangChoi && cboBanChuyen.Items.Count > 0;
            btnChuyenBan.Enabled = isDangChoi && cboBanChuyen.Items.Count > 0;

            cboDichVu.Enabled = isDangChoi;
            nudSoLuong.Enabled = isDangChoi;
            btnThemMon.Enabled = isDangChoi;
            btnGiamSL.Enabled = isDangChoi;
            btnXoaMon.Enabled = isDangChoi;
            btnThanhToan.Enabled = isDangChoi;

            if (isDangChoi)
            {
                _currentHoaDon = _hdBus.LayHoaDonDangMoTheoBan(ban.MaBan);
                if (_currentHoaDon != null)
                {
                    _openStartTimes[ban.MaBan] = _currentHoaDon.GioBatDau;
                    _dtChiTietHoaDon = _hdBus.LayChiTietHoaDonTable(_currentHoaDon.MaHD);
                    dgvDichVu.DataSource = _dtChiTietHoaDon;
                    lblMaHD.Text = $"Mã hóa đơn: #{_currentHoaDon.MaHD}";
                    lblGioBatDau.Text = $"Giờ bắt đầu: {_currentHoaDon.GioBatDau:HH:mm:ss dd/MM/yyyy}";
                    UpdateLiveInvoiceSummary();
                }
            }
            else
            {
                _currentHoaDon = null;
                _dtChiTietHoaDon = null;
                dgvDichVu.DataSource = null;
                lblMaHD.Text = "Mã hóa đơn: --";
                lblGioBatDau.Text = "Giờ bắt đầu: --";
                lblThoiGianChoi.Text = "Thời gian đã chơi: 00:00:00";
                lblTienGioTamTinh.Text = "Tiền giờ tạm tính: 0 đ";
                lblTienDichVu.Text = "Tiền dịch vụ: 0 đ";
                lblTongTamTinh.Text = "Tổng tạm tính: 0 đ";
            }

            sslTrangThai.Text = $"Đang chọn {ban.TenBan} ({ban.TrangThai})";
        }

        private void ClearBanSelection()
        {
            _selectedBan = null;
            _currentHoaDon = null;
            _dtChiTietHoaDon = null;
            dgvDichVu.DataSource = null;
            btnMoBan.Enabled = false;
            btnBaoTri.Enabled = false;
            btnChuyenBan.Enabled = false;
            btnThemMon.Enabled = false;
            btnGiamSL.Enabled = false;
            btnXoaMon.Enabled = false;
            btnThanhToan.Enabled = false;
        }

        private void UpdateLiveInvoiceSummary()
        {
            if (_selectedBan == null || _currentHoaDon == null || _selectedBan.TrangThai != "Đang chơi") return;

            DateTime now = DateTime.Now;
            TimeSpan elapsed = now - _currentHoaDon.GioBatDau;
            if (elapsed.TotalSeconds < 0) elapsed = TimeSpan.Zero;

            lblThoiGianChoi.Text = $"Thời gian đã chơi: {(int)elapsed.TotalHours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";

            decimal tienGio = _hdBus.TinhTienGioChoi(
                _currentHoaDon.GioBatDau, now, _selectedBan.GiaTheoGio, true, out _, out _);

            decimal tienDV = 0;
            if (_dtChiTietHoaDon != null)
            {
                foreach (DataRow row in _dtChiTietHoaDon.Rows)
                {
                    if (row.RowState != DataRowState.Deleted)
                    {
                        tienDV += Convert.ToDecimal(row["ThanhTien"]);
                    }
                }
            }

            lblTienGioTamTinh.Text = $"Tiền giờ tạm tính (làm tròn 15p): {tienGio:N0} đ";
            lblTienDichVu.Text = $"Tiền dịch vụ: {tienDV:N0} đ";
            lblTongTamTinh.Text = $"Tổng tạm tính: {(tienGio + tienDV):N0} đ";
        }

        private void tmrThoiGian_Tick(object? sender, EventArgs e)
        {
            UpdateClock();
            foreach (var kv in _banButtons)
            {
                if (kv.Value.Tag is BanBidaDTO ban && ban.TrangThai == "Đang chơi")
                {
                    ApplyBanButtonAppearance(kv.Value, ban);
                }
            }
            UpdateLiveInvoiceSummary();
        }

        private void UpdateClock()
        {
            sslDongHo.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void cboLocLoaiBan_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadSoDoBan();
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            LoadMenuDichVu();
            LoadSoDoBan();
        }

        private void btnMoBan_Click(object? sender, EventArgs e)
        {
            if (_selectedBan == null) return;
            try
            {
                _hdBus.MoBan(_selectedBan.MaBan);
                LoadSoDoBan(_selectedBan.MaBan);
                sslTrangThai.Text = $"Đã mở {_selectedBan.TenBan}.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể mở bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBaoTri_Click(object? sender, EventArgs e)
        {
            if (_selectedBan == null) return;
            try
            {
                bool chuyenSangBaoTri = _selectedBan.TrangThai != "Bảo trì";
                _banBus.CapNhatTrangThaiBaoTri(_selectedBan.MaBan, chuyenSangBaoTri);
                LoadSoDoBan(_selectedBan.MaBan);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnChuyenBan_Click(object? sender, EventArgs e)
        {
            if (_selectedBan == null || _currentHoaDon == null) return;
            if (cboBanChuyen.SelectedValue is not int maBanMoi)
            {
                MessageBox.Show("Không có bàn trống khả dụng để chuyển.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string tenBanCu = _selectedBan.TenBan;
                string tenBanMoi = cboBanChuyen.Text;
                if (MessageBox.Show($"Chuyển hóa đơn #{_currentHoaDon.MaHD} từ {tenBanCu} sang {tenBanMoi}?",
                    "Xác nhận chuyển bàn", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                _hdBus.ChuyenBan(_currentHoaDon.MaHD, _selectedBan.MaBan, maBanMoi);
                LoadSoDoBan(maBanMoi);
                sslTrangThai.Text = $"Đã chuyển {tenBanCu} -> {tenBanMoi}.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi chuyển bàn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemMon_Click(object? sender, EventArgs e)
        {
            errMain.Clear();
            if (_currentHoaDon == null || _dtChiTietHoaDon == null)
            {
                MessageBox.Show("Vui lòng chọn một bàn đang chơi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cboDichVu.SelectedItem is not MenuDichVuDTO item)
            {
                errMain.SetError(cboDichVu, "Vui lòng chọn dịch vụ.");
                return;
            }

            int soLuong = (int)nudSoLuong.Value;
            try
            {
                decimal tienDV = _hdBus.ThemMonVaoDataTable(_currentHoaDon.MaHD, _dtChiTietHoaDon, item.MaDV, soLuong);
                _currentHoaDon.TienDichVu = tienDV;
                UpdateLiveInvoiceSummary();
                sslTrangThai.Text = $"Đã thêm {soLuong} x {item.TenDV} vào hóa đơn #{_currentHoaDon.MaHD}.";
            }
            catch (Exception ex)
            {
                errMain.SetError(nudSoLuong, ex.Message);
                MessageBox.Show(ex.Message, "Cảnh báo gọi dịch vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGiamSL_Click(object? sender, EventArgs e)
        {
            if (_currentHoaDon == null || _dtChiTietHoaDon == null || dgvDichVu.CurrentRow == null) return;
            try
            {
                int maDV = Convert.ToInt32(dgvDichVu.CurrentRow.Cells["colMaDV"].Value);
                decimal tienDV = _hdBus.GiamSoLuongMonTrongDataTable(_currentHoaDon.MaHD, _dtChiTietHoaDon, maDV, 1);
                _currentHoaDon.TienDichVu = tienDV;
                UpdateLiveInvoiceSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cập nhật dịch vụ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaMon_Click(object? sender, EventArgs e)
        {
            if (_currentHoaDon == null || _dtChiTietHoaDon == null || dgvDichVu.CurrentRow == null) return;
            try
            {
                int maDV = Convert.ToInt32(dgvDichVu.CurrentRow.Cells["colMaDV"].Value);
                string tenDV = dgvDichVu.CurrentRow.Cells["colTenDV"].Value?.ToString() ?? "";
                if (MessageBox.Show($"Xóa món '{tenDV}' khỏi hóa đơn #{_currentHoaDon.MaHD}?",
                    "Xác nhận hủy món", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                decimal tienDV = _hdBus.XoaMonTrongDataTable(_currentHoaDon.MaHD, _dtChiTietHoaDon, maDV);
                _currentHoaDon.TienDichVu = tienDV;
                UpdateLiveInvoiceSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi xóa dịch vụ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThanhToan_Click(object? sender, EventArgs e)
        {
            if (_selectedBan == null || _currentHoaDon == null || _dtChiTietHoaDon == null) return;

            using var frm = new frmThanhToan(_currentHoaDon, _dtChiTietHoaDon);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                LoadMenuDichVu();
                LoadSoDoBan(_selectedBan.MaBan);
                sslTrangThai.Text = $"Đã thanh toán hoàn tất hóa đơn bàn {_selectedBan.TenBan}.";
            }
        }

        private void mnuLamMoi_Click(object? sender, EventArgs e) => btnLamMoi_Click(sender, e);

        private void mnuQuanLyMenu_Click(object? sender, EventArgs e)
        {
            using var frm = new frmQuanLyMenu();
            frm.ShowDialog(this);
            LoadMenuDichVu();
            LoadSoDoBan();
        }

        private void mnuMoBaoCao_Click(object? sender, EventArgs e)
        {
            using var frm = new frmStatistics();
            frm.ShowDialog(this);
        }

        private void mnuThoat_Click(object? sender, EventArgs e) => Close();
    }
}
