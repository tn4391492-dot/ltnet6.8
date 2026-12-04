using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL _dal = new ThongKeDAL();

        public ThongKeTongQuanDTO LayTongQuan(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            ValidateKhoangNgay(tuNgay, denNgay);
            return _dal.GetTongQuan(tuNgay, denNgay, loaiBan);
        }

        public List<DoanhThuNgayDTO> LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            ValidateKhoangNgay(tuNgay, denNgay);
            return _dal.GetDoanhThuTheoNgay(tuNgay, denNgay, loaiBan);
        }

        public List<HieuSuatBanDTO> LayHieuSuatTheoBan(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            ValidateKhoangNgay(tuNgay, denNgay);
            return _dal.GetHieuSuatTheoBan(tuNgay, denNgay, loaiBan);
        }

        public List<KhungGioDTO> LayThongKeKhungGio(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            ValidateKhoangNgay(tuNgay, denNgay);
            return _dal.GetThongKeKhungGio(tuNgay, denNgay, loaiBan);
        }

        public List<TopDichVuDTO> LayTop5DichVu(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            ValidateKhoangNgay(tuNgay, denNgay);
            return _dal.GetTop5DichVu(tuNgay, denNgay, loaiBan);
        }

        public List<CanhBaoTonKhoDTO> LayCanhBaoTonKho(int nguong = 10) => _dal.GetCanhBaoTonKho(nguong);

        public void XuatCsvCanhBaoNhapHang(string filePath, List<CanhBaoTonKhoDTO> items)
        {
            var sb = new StringBuilder();
            sb.AppendLine("MaDV,TenDV,LoaiDV,DonGia,TonKhoHienTai,DinhMucToiThieu,CanNhapThem,TrangThaiCanhBao");
            foreach (var item in items)
            {
                int canNhapThem = Math.Max(0, 20 - item.TonKho);
                string ten = $"\"{item.TenDV.Replace("\"", "\"\"")}\"";
                string loai = $"\"{item.LoaiDV.Replace("\"", "\"\"")}\"";
                string trangThai = $"\"{item.TrangThaiCanhBao}\"";
                sb.AppendLine($"{item.MaDV},{ten},{loai},{item.DonGia:0},{item.TonKho},{item.DinhMucToiThieu},{canNhapThem},{trangThai}");
            }
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }

        private static void ValidateKhoangNgay(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay.Date > denNgay.Date)
                throw new ArgumentException("Ngày bắt đầu ('Từ ngày') không được lớn hơn ngày kết thúc ('Đến ngày').");
        }
    }
}
