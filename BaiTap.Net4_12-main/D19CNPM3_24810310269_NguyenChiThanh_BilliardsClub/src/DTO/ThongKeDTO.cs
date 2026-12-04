using System;
using System.Collections.Generic;

namespace BilliardsClub.DTO
{
    public class ThongKeTongQuanDTO
    {
        public decimal TongDoanhThu { get; set; }
        public decimal TongTienGio { get; set; }
        public decimal TongTienDichVu { get; set; }
        public decimal TongGiamGia { get; set; }
        public int SoLuotKhach { get; set; }
    }

    public class DoanhThuNgayDTO
    {
        public DateTime Ngay { get; set; }
        public int SoHoaDon { get; set; }
        public decimal TienGio { get; set; }
        public decimal TienDichVu { get; set; }
        public decimal GiamGia { get; set; }
        public decimal TongDoanhThu { get; set; }
    }

    public class HieuSuatBanDTO
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public string LoaiBan { get; set; } = string.Empty;
        public int SoLuotMo { get; set; }
        public decimal TongGioChoi { get; set; }
        public decimal DoanhThuGio { get; set; }
        public decimal DoanhThuDichVu { get; set; }
        public decimal TongDoanhThu { get; set; }
    }

    public class KhungGioDTO
    {
        public string KhungGio { get; set; } = string.Empty;
        public int SoLuotMo { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class TopDichVuDTO
    {
        public int MaDV { get; set; }
        public string TenDV { get; set; } = string.Empty;
        public string LoaiDV { get; set; } = string.Empty;
        public int TongSoLuong { get; set; }
        public decimal TongDoanhThu { get; set; }
    }

    public class CanhBaoTonKhoDTO
    {
        public int MaDV { get; set; }
        public string TenDV { get; set; } = string.Empty;
        public string LoaiDV { get; set; } = string.Empty;
        public decimal DonGia { get; set; }
        public int TonKho { get; set; }
        public int DinhMucToiThieu { get; set; } = 10;
        public string TrangThaiCanhBao => TonKho <= 5 ? "NGUY HIỂM - CẦN NHẬP GẤP" : "SẮP HẾT HÀNG";
    }
}
