using System;
using System.Collections.Generic;
using BilliardsClub.DTO;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL
{
    public class ThongKeDAL
    {
        public ThongKeTongQuanDTO GetTongQuan(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            const string sql = @"
                SELECT
                    ISNULL(SUM(CASE WHEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) > 0
                                    THEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) ELSE 0 END), 0) AS TongDoanhThu,
                    ISNULL(SUM(hd.TienGioChoi), 0) AS TongTienGio,
                    ISNULL(SUM(hd.TienDichVu), 0) AS TongTienDichVu,
                    ISNULL(SUM(hd.GiamGia), 0) AS TongGiamGia,
                    COUNT(hd.MaHD) AS SoLuotKhach
                FROM dbo.HoaDon hd
                INNER JOIN dbo.BanBida b ON hd.MaBan = b.MaBan
                WHERE hd.TrangThai = 1
                  AND hd.GioKetThuc >= @TuNgay AND hd.GioKetThuc < @DenNgayExclusive
                  AND (@LoaiBan IS NULL OR @LoaiBan = N'' OR b.LoaiBan = @LoaiBan)";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            AddDateAndTypeParams(cmd, tuNgay, denNgay, loaiBan);

            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return new ThongKeTongQuanDTO();

            return new ThongKeTongQuanDTO
            {
                TongDoanhThu = rd.GetDecimal(0),
                TongTienGio = rd.GetDecimal(1),
                TongTienDichVu = rd.GetDecimal(2),
                TongGiamGia = rd.GetDecimal(3),
                SoLuotKhach = rd.GetInt32(4)
            };
        }

        public List<DoanhThuNgayDTO> GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            var list = new List<DoanhThuNgayDTO>();
            const string sql = @"
                SELECT
                    CAST(hd.GioKetThuc AS DATE) AS Ngay,
                    COUNT(hd.MaHD) AS SoHoaDon,
                    ISNULL(SUM(hd.TienGioChoi), 0) AS TienGio,
                    ISNULL(SUM(hd.TienDichVu), 0) AS TienDichVu,
                    ISNULL(SUM(hd.GiamGia), 0) AS GiamGia,
                    ISNULL(SUM(CASE WHEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) > 0
                                    THEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) ELSE 0 END), 0) AS TongDoanhThu
                FROM dbo.HoaDon hd
                INNER JOIN dbo.BanBida b ON hd.MaBan = b.MaBan
                WHERE hd.TrangThai = 1
                  AND hd.GioKetThuc >= @TuNgay AND hd.GioKetThuc < @DenNgayExclusive
                  AND (@LoaiBan IS NULL OR @LoaiBan = N'' OR b.LoaiBan = @LoaiBan)
                GROUP BY CAST(hd.GioKetThuc AS DATE)
                ORDER BY Ngay";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            AddDateAndTypeParams(cmd, tuNgay, denNgay, loaiBan);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new DoanhThuNgayDTO
                {
                    Ngay = rd.GetDateTime(0),
                    SoHoaDon = rd.GetInt32(1),
                    TienGio = rd.GetDecimal(2),
                    TienDichVu = rd.GetDecimal(3),
                    GiamGia = rd.GetDecimal(4),
                    TongDoanhThu = rd.GetDecimal(5)
                });
            }
            return list;
        }

        public List<HieuSuatBanDTO> GetHieuSuatTheoBan(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            var list = new List<HieuSuatBanDTO>();
            const string sql = @"
                SELECT
                    b.MaBan,
                    b.TenBan,
                    b.LoaiBan,
                    COUNT(hd.MaHD) AS SoLuotMo,
                    CAST(ISNULL(SUM(DATEDIFF(MINUTE, hd.GioBatDau, hd.GioKetThuc)) / 60.0, 0) AS DECIMAL(10, 2)) AS TongGioChoi,
                    ISNULL(SUM(hd.TienGioChoi), 0) AS DoanhThuGio,
                    ISNULL(SUM(hd.TienDichVu), 0) AS DoanhThuDichVu,
                    ISNULL(SUM(CASE WHEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) > 0
                                    THEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) ELSE 0 END), 0) AS TongDoanhThu
                FROM dbo.BanBida b
                LEFT JOIN dbo.HoaDon hd ON b.MaBan = hd.MaBan
                    AND hd.TrangThai = 1
                    AND hd.GioKetThuc >= @TuNgay AND hd.GioKetThuc < @DenNgayExclusive
                WHERE (@LoaiBan IS NULL OR @LoaiBan = N'' OR b.LoaiBan = @LoaiBan)
                GROUP BY b.MaBan, b.TenBan, b.LoaiBan
                ORDER BY TongDoanhThu DESC, b.MaBan";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            AddDateAndTypeParams(cmd, tuNgay, denNgay, loaiBan);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new HieuSuatBanDTO
                {
                    MaBan = rd.GetInt32(0),
                    TenBan = rd.GetString(1),
                    LoaiBan = rd.GetString(2),
                    SoLuotMo = rd.GetInt32(3),
                    TongGioChoi = rd.GetDecimal(4),
                    DoanhThuGio = rd.GetDecimal(5),
                    DoanhThuDichVu = rd.GetDecimal(6),
                    TongDoanhThu = rd.GetDecimal(7)
                });
            }
            return list;
        }

        public List<KhungGioDTO> GetThongKeKhungGio(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            var dict = new Dictionary<string, (int SoLuot, decimal DoanhThu)>
            {
                ["Sáng (08h-12h)"] = (0, 0m),
                ["Chiều (12h-18h)"] = (0, 0m),
                ["Tối (18h-24h)"] = (0, 0m),
                ["Đêm (00h-08h)"] = (0, 0m)
            };

            const string sql = @"
                SELECT
                    CASE
                        WHEN DATEPART(HOUR, hd.GioBatDau) >= 8 AND DATEPART(HOUR, hd.GioBatDau) < 12 THEN N'Sáng (08h-12h)'
                        WHEN DATEPART(HOUR, hd.GioBatDau) >= 12 AND DATEPART(HOUR, hd.GioBatDau) < 18 THEN N'Chiều (12h-18h)'
                        WHEN DATEPART(HOUR, hd.GioBatDau) >= 18 AND DATEPART(HOUR, hd.GioBatDau) <= 23 THEN N'Tối (18h-24h)'
                        ELSE N'Đêm (00h-08h)'
                    END AS KhungGio,
                    COUNT(hd.MaHD) AS SoLuotMo,
                    ISNULL(SUM(CASE WHEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) > 0
                                    THEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) ELSE 0 END), 0) AS DoanhThu
                FROM dbo.HoaDon hd
                INNER JOIN dbo.BanBida b ON hd.MaBan = b.MaBan
                WHERE hd.TrangThai = 1
                  AND hd.GioKetThuc >= @TuNgay AND hd.GioKetThuc < @DenNgayExclusive
                  AND (@LoaiBan IS NULL OR @LoaiBan = N'' OR b.LoaiBan = @LoaiBan)
                GROUP BY
                    CASE
                        WHEN DATEPART(HOUR, hd.GioBatDau) >= 8 AND DATEPART(HOUR, hd.GioBatDau) < 12 THEN N'Sáng (08h-12h)'
                        WHEN DATEPART(HOUR, hd.GioBatDau) >= 12 AND DATEPART(HOUR, hd.GioBatDau) < 18 THEN N'Chiều (12h-18h)'
                        WHEN DATEPART(HOUR, hd.GioBatDau) >= 18 AND DATEPART(HOUR, hd.GioBatDau) <= 23 THEN N'Tối (18h-24h)'
                        ELSE N'Đêm (00h-08h)'
                    END";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            AddDateAndTypeParams(cmd, tuNgay, denNgay, loaiBan);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                string key = rd.GetString(0);
                dict[key] = (rd.GetInt32(1), rd.GetDecimal(2));
            }

            var list = new List<KhungGioDTO>();
            foreach (var kv in dict)
            {
                if (kv.Key == "Đêm (00h-08h)" && kv.Value.SoLuot == 0) continue;
                list.Add(new KhungGioDTO
                {
                    KhungGio = kv.Key,
                    SoLuotMo = kv.Value.SoLuot,
                    DoanhThu = kv.Value.DoanhThu
                });
            }
            return list;
        }

        public List<TopDichVuDTO> GetTop5DichVu(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            var list = new List<TopDichVuDTO>();
            const string sql = @"
                SELECT TOP 5
                    m.MaDV,
                    m.TenDV,
                    m.LoaiDV,
                    SUM(ct.SoLuong) AS TongSoLuong,
                    SUM(ct.SoLuong * ct.DonGia) AS TongDoanhThu
                FROM dbo.ChiTietHoaDon ct
                INNER JOIN dbo.HoaDon hd ON ct.MaHD = hd.MaHD
                INNER JOIN dbo.BanBida b ON hd.MaBan = b.MaBan
                INNER JOIN dbo.MenuDichVu m ON ct.MaDV = m.MaDV
                WHERE hd.TrangThai = 1
                  AND hd.GioKetThuc >= @TuNgay AND hd.GioKetThuc < @DenNgayExclusive
                  AND (@LoaiBan IS NULL OR @LoaiBan = N'' OR b.LoaiBan = @LoaiBan)
                GROUP BY m.MaDV, m.TenDV, m.LoaiDV
                ORDER BY TongSoLuong DESC, TongDoanhThu DESC";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            AddDateAndTypeParams(cmd, tuNgay, denNgay, loaiBan);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new TopDichVuDTO
                {
                    MaDV = rd.GetInt32(0),
                    TenDV = rd.GetString(1),
                    LoaiDV = rd.GetString(2),
                    TongSoLuong = rd.GetInt32(3),
                    TongDoanhThu = rd.GetDecimal(4)
                });
            }
            return list;
        }

        public List<CanhBaoTonKhoDTO> GetCanhBaoTonKho(int nguongTonKho = 10)
        {
            var list = new List<CanhBaoTonKhoDTO>();
            const string sql = @"
                SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho
                FROM dbo.MenuDichVu
                WHERE LoaiDV IN (N'Đồ ăn', N'Đồ uống')
                  AND TonKho <= @Nguong
                ORDER BY TonKho ASC, TenDV ASC";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Nguong", nguongTonKho);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new CanhBaoTonKhoDTO
                {
                    MaDV = rd.GetInt32(0),
                    TenDV = rd.GetString(1),
                    LoaiDV = rd.GetString(2),
                    DonGia = rd.GetDecimal(3),
                    TonKho = rd.GetInt32(4),
                    DinhMucToiThieu = nguongTonKho
                });
            }
            return list;
        }

        private static void AddDateAndTypeParams(SqlCommand cmd, DateTime tuNgay, DateTime denNgay, string? loaiBan)
        {
            cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
            cmd.Parameters.AddWithValue("@DenNgayExclusive", denNgay.Date.AddDays(1));
            cmd.Parameters.AddWithValue("@LoaiBan", string.IsNullOrWhiteSpace(loaiBan) ? DBNull.Value : loaiBan.Trim());
        }
    }
}
