using System;
using System.Collections.Generic;
using System.Data;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL _hdDal = new HoaDonDAL();
        private readonly MenuDichVuDAL _menuDal = new MenuDichVuDAL();

        public Dictionary<int, DateTime> LayThoiGianMoBanDangChoi() => _hdDal.GetThoiGianMoBanDangChoi();

        public HoaDonDTO? LayHoaDonDangMoTheoBan(int maBan) => _hdDal.GetHoaDonDangMoTheoBan(maBan);

        public int MoBan(int maBan)
        {
            if (maBan <= 0) throw new ArgumentException("Vui lòng chọn bàn hợp lệ.");
            return _hdDal.MoBan(maBan);
        }

        public void ChuyenBan(int maHD, int maBanCu, int maBanMoi)
        {
            if (maHD <= 0) throw new ArgumentException("Không có hóa đơn đang mở.");
            if (maBanCu == maBanMoi) throw new ArgumentException("Bàn chuyển đến phải khác bàn hiện tại.");
            _hdDal.ChuyenBan(maHD, maBanCu, maBanMoi);
        }

        public DataTable LayChiTietHoaDonTable(int maHD) => _hdDal.GetChiTietHoaDonTable(maHD);

        public decimal ThemMonVaoDataTable(int maHD, DataTable dtChiTiet, int maDV, int soLuongThem)
        {
            if (maHD <= 0) throw new InvalidOperationException("Bàn chưa được mở hóa đơn.");
            if (soLuongThem <= 0) throw new ArgumentException("Số lượng gọi thêm phải lớn hơn 0.");

            var menu = _menuDal.GetMenuById(maDV)
                ?? throw new InvalidOperationException("Không tìm thấy dịch vụ trong thực đơn.");

            DataRow? existingRow = null;
            int soLuongHienTai = 0;
            foreach (DataRow row in dtChiTiet.Rows)
            {
                if (row.RowState != DataRowState.Deleted && Convert.ToInt32(row["MaDV"]) == maDV)
                {
                    existingRow = row;
                    soLuongHienTai = Convert.ToInt32(row["SoLuong"]);
                    break;
                }
            }

            int tongSoLuongSauKhiThem = soLuongHienTai + soLuongThem;

            // Kiểm tra tồn kho trước khi cho phép gọi đối với nhóm "Đồ ăn" và "Đồ uống"
            if (!string.Equals(menu.LoaiDV, "Phụ kiện", StringComparison.OrdinalIgnoreCase) &&
                tongSoLuongSauKhiThem > menu.TonKho)
            {
                throw new InvalidOperationException(
                    $"Mặt hàng '{menu.TenDV}' ({menu.LoaiDV}) chỉ còn tồn {menu.TonKho}. " +
                    $"Không đủ đáp ứng tổng số lượng {tongSoLuongSauKhiThem}.");
            }

            if (existingRow != null)
            {
                existingRow["SoLuong"] = tongSoLuongSauKhiThem;
                decimal donGia = Convert.ToDecimal(existingRow["DonGia"]);
                existingRow["ThanhTien"] = tongSoLuongSauKhiThem * donGia;
            }
            else
            {
                DataRow newRow = dtChiTiet.NewRow();
                newRow["MaHD"] = maHD;
                newRow["MaDV"] = menu.MaDV;
                newRow["TenDV"] = menu.TenDV;
                newRow["LoaiDV"] = menu.LoaiDV;
                newRow["SoLuong"] = soLuongThem;
                newRow["DonGia"] = menu.DonGia;
                newRow["ThanhTien"] = soLuongThem * menu.DonGia;
                dtChiTiet.Rows.Add(newRow);
            }

            return _hdDal.LuuThayDoiChiTietDisconnected(maHD, dtChiTiet);
        }

        public decimal GiamSoLuongMonTrongDataTable(int maHD, DataTable dtChiTiet, int maDV, int soLuongGiam = 1)
        {
            if (maHD <= 0) throw new InvalidOperationException("Không có hóa đơn đang mở.");

            DataRow? targetRow = null;
            foreach (DataRow row in dtChiTiet.Rows)
            {
                if (row.RowState != DataRowState.Deleted && Convert.ToInt32(row["MaDV"]) == maDV)
                {
                    targetRow = row;
                    break;
                }
            }

            if (targetRow == null) throw new InvalidOperationException("Không tìm thấy dịch vụ cần giảm.");

            int soLuongMoi = Convert.ToInt32(targetRow["SoLuong"]) - soLuongGiam;
            if (soLuongMoi <= 0)
            {
                targetRow.Delete();
            }
            else
            {
                targetRow["SoLuong"] = soLuongMoi;
                targetRow["ThanhTien"] = soLuongMoi * Convert.ToDecimal(targetRow["DonGia"]);
            }

            return _hdDal.LuuThayDoiChiTietDisconnected(maHD, dtChiTiet);
        }

        public decimal XoaMonTrongDataTable(int maHD, DataTable dtChiTiet, int maDV)
        {
            if (maHD <= 0) throw new InvalidOperationException("Không có hóa đơn đang mở.");

            DataRow? targetRow = null;
            foreach (DataRow row in dtChiTiet.Rows)
            {
                if (row.RowState != DataRowState.Deleted && Convert.ToInt32(row["MaDV"]) == maDV)
                {
                    targetRow = row;
                    break;
                }
            }

            if (targetRow == null) throw new InvalidOperationException("Không tìm thấy dịch vụ cần xóa.");
            targetRow.Delete();

            return _hdDal.LuuThayDoiChiTietDisconnected(maHD, dtChiTiet);
        }

        public decimal TinhTienGioChoi(DateTime gioBatDau, DateTime gioKetThuc, decimal giaTheoGio, bool lamTronBlock15Phut, out double tongPhut, out decimal soGioTinhTien)
        {
            tongPhut = Math.Max(1, (gioKetThuc - gioBatDau).TotalMinutes);
            if (lamTronBlock15Phut)
            {
                int soBlock = Math.Max(1, (int)Math.Ceiling(tongPhut / 15.0));
                soGioTinhTien = soBlock * 0.25m;
            }
            else
            {
                soGioTinhTien = Math.Round((decimal)tongPhut / 60m, 4);
            }
            return Math.Round(soGioTinhTien * giaTheoGio, 0);
        }

        public void ThanhToanHoaDon(int maHD, int maBan, DateTime gioKetThuc, decimal tienGioChoi, decimal tienDichVu, decimal giamGia)
        {
            if (maHD <= 0 || maBan <= 0) throw new ArgumentException("Thông tin hóa đơn hoặc bàn không hợp lệ.");
            if (tienGioChoi < 0 || tienDichVu < 0 || giamGia < 0)
                throw new ArgumentException("Số tiền và giảm giá không được âm.");
            if (giamGia > tienGioChoi + tienDichVu)
                throw new ArgumentException("Giảm giá không được vượt quá tổng tiền giờ và dịch vụ.");

            _hdDal.ThanhToanHoaDon(maHD, maBan, gioKetThuc, tienGioChoi, tienDichVu, giamGia);
        }
    }
}
