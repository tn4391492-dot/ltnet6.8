using System;
using System.Data;
using System.Windows.Forms;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmThanhToan : Form
    {
        private readonly HoaDonBUS _hdBus = new HoaDonBUS();
        private readonly HoaDonDTO _hoaDon;
        private readonly DataTable _dtChiTiet;
        private readonly DateTime _gioKetThuc;

        private decimal _tienGioChoi;
        private decimal _tienDichVu;

        public frmThanhToan(HoaDonDTO hoaDon, DataTable dtChiTiet)
        {
            _hoaDon = hoaDon;
            _dtChiTiet = dtChiTiet.Copy();
            _gioKetThuc = DateTime.Now;
            InitializeComponent();
        }

        private void frmThanhToan_Load(object? sender, EventArgs e)
        {
            lblTenBan.Text = $"Hóa đơn #{_hoaDon.MaHD} | {_hoaDon.TenBan}";
            lblLoaiGia.Text = $"Loại bàn: {_hoaDon.LoaiBan} | Giá: {_hoaDon.GiaTheoGio:N0} đ/giờ";
            lblGioVao.Text = $"Giờ bắt đầu: {_hoaDon.GioBatDau:HH:mm:ss dd/MM/yyyy}";
            lblGioRa.Text = $"Giờ kết thúc: {_gioKetThuc:HH:mm:ss dd/MM/yyyy}";

            dgvChiTiet.DataSource = _dtChiTiet;

            _tienDichVu = 0;
            foreach (DataRow row in _dtChiTiet.Rows)
            {
                if (row.RowState != DataRowState.Deleted)
                {
                    _tienDichVu += Convert.ToDecimal(row["ThanhTien"]);
                }
            }
            lblTienDichVu.Text = $"Tiền dịch vụ: {_tienDichVu:N0} đ";
            RecalculateTotals();
        }

        private void RecalculateTotals()
        {
            errThanhToan.Clear();
            _tienGioChoi = _hdBus.TinhTienGioChoi(
                _hoaDon.GioBatDau,
                _gioKetThuc,
                _hoaDon.GiaTheoGio,
                chkLamTron15Phut.Checked,
                out double tongPhut,
                out decimal soGio);

            lblThoiLuong.Text = $"Tổng thời gian: {tongPhut:N1} phút (Quy đổi: {soGio:0.##} giờ)";
            lblTienGio.Text = $"Tiền giờ chơi: {_tienGioChoi:N0} đ";

            decimal giamGia = nudGiamGia.Value;
            decimal tongTruocGiam = _tienGioChoi + _tienDichVu;
            if (giamGia > tongTruocGiam)
            {
                errThanhToan.SetError(nudGiamGia, "Giảm giá không được lớn hơn tổng tiền.");
            }
            decimal tongTra = Math.Max(0, tongTruocGiam - giamGia);
            lblTongThanhToan.Text = $"TỔNG KHÁCH CẦN TRẢ: {tongTra:N0} đ";
        }

        private void chkLamTron15Phut_CheckedChanged(object? sender, EventArgs e) => RecalculateTotals();

        private void nudGiamGia_ValueChanged(object? sender, EventArgs e) => RecalculateTotals();

        private void btnXacNhanThanhToan_Click(object? sender, EventArgs e)
        {
            errThanhToan.Clear();
            decimal giamGia = nudGiamGia.Value;
            decimal tongTruocGiam = _tienGioChoi + _tienDichVu;

            if (giamGia > tongTruocGiam)
            {
                errThanhToan.SetError(nudGiamGia, "Giảm giá không được vượt quá tổng tiền giờ và dịch vụ.");
                return;
            }

            decimal tongTra = tongTruocGiam - giamGia;
            string confirmMsg =
                $"Xác nhận thanh toán Hóa đơn #{_hoaDon.MaHD} ({_hoaDon.TenBan}):\n" +
                $"- Tiền giờ chơi: {_tienGioChoi:N0} đ\n" +
                $"- Tiền dịch vụ: {_tienDichVu:N0} đ\n" +
                $"- Giảm giá: {giamGia:N0} đ\n" +
                $"- TỔNG THANH TOÁN: {tongTra:N0} đ";

            if (MessageBox.Show(confirmMsg, "Xác nhận Thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _hdBus.ThanhToanHoaDon(_hoaDon.MaHD, _hoaDon.MaBan, _gioKetThuc, _tienGioChoi, _tienDichVu, giamGia);
                MessageBox.Show("Thanh toán thành công! Đã cập nhật kho hàng và trả bàn về trạng thái Trống.",
                    "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Thanh toán thất bại (Giao dịch đã Rollback):\n{ex.Message}",
                    "Lỗi SqlTransaction", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
