using System;
using System.Collections.Generic;
using BilliardsClub.DTO;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL
{
    public class MenuDichVuDAL
    {
        public List<MenuDichVuDTO> GetAllMenu(string? tuKhoa = null, string? loaiDV = null)
        {
            var list = new List<MenuDichVuDTO>();
            const string sql = @"
                SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho
                FROM dbo.MenuDichVu
                WHERE (@TuKhoa IS NULL OR TenDV LIKE @Pattern)
                  AND (@LoaiDV IS NULL OR @LoaiDV = N'' OR LoaiDV = @LoaiDV)
                ORDER BY LoaiDV, TenDV";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);

            bool hasKeyword = !string.IsNullOrWhiteSpace(tuKhoa);
            cmd.Parameters.AddWithValue("@TuKhoa", hasKeyword ? tuKhoa!.Trim() : DBNull.Value);
            cmd.Parameters.AddWithValue("@Pattern", hasKeyword ? $"%{tuKhoa!.Trim()}%" : DBNull.Value);
            cmd.Parameters.AddWithValue("@LoaiDV", string.IsNullOrWhiteSpace(loaiDV) ? DBNull.Value : loaiDV!.Trim());

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(MapMenu(rd));
            }
            return list;
        }

        public MenuDichVuDTO? GetMenuById(int maDV)
        {
            const string sql = "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM dbo.MenuDichVu WHERE MaDV = @MaDV";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaDV", maDV);

            using var rd = cmd.ExecuteReader();
            return rd.Read() ? MapMenu(rd) : null;
        }

        public int InsertMenu(MenuDichVuDTO item)
        {
            const string sql = @"
                INSERT INTO dbo.MenuDichVu (TenDV, LoaiDV, DonGia, TonKho)
                VALUES (@TenDV, @LoaiDV, @DonGia, @TonKho);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TenDV", item.TenDV.Trim());
            cmd.Parameters.AddWithValue("@LoaiDV", item.LoaiDV.Trim());
            cmd.Parameters.AddWithValue("@DonGia", item.DonGia);
            cmd.Parameters.AddWithValue("@TonKho", item.TonKho);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void UpdateMenu(MenuDichVuDTO item)
        {
            const string sql = @"
                UPDATE dbo.MenuDichVu
                SET TenDV = @TenDV, LoaiDV = @LoaiDV, DonGia = @DonGia, TonKho = @TonKho
                WHERE MaDV = @MaDV";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaDV", item.MaDV);
            cmd.Parameters.AddWithValue("@TenDV", item.TenDV.Trim());
            cmd.Parameters.AddWithValue("@LoaiDV", item.LoaiDV.Trim());
            cmd.Parameters.AddWithValue("@DonGia", item.DonGia);
            cmd.Parameters.AddWithValue("@TonKho", item.TonKho);
            cmd.ExecuteNonQuery();
        }

        public void DeleteMenu(int maDV)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();

            using (var cmdCheck = new SqlCommand("SELECT COUNT(1) FROM dbo.ChiTietHoaDon WHERE MaDV = @MaDV", conn))
            {
                cmdCheck.Parameters.AddWithValue("@MaDV", maDV);
                int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                if (count > 0)
                {
                    throw new InvalidOperationException("Không thể xóa dịch vụ đã phát sinh trong lịch sử hóa đơn.");
                }
            }

            using var cmd = new SqlCommand("DELETE FROM dbo.MenuDichVu WHERE MaDV = @MaDV", conn);
            cmd.Parameters.AddWithValue("@MaDV", maDV);
            cmd.ExecuteNonQuery();
        }

        private static MenuDichVuDTO MapMenu(SqlDataReader rd)
        {
            return new MenuDichVuDTO
            {
                MaDV = rd.GetInt32(0),
                TenDV = rd.GetString(1),
                LoaiDV = rd.GetString(2),
                DonGia = rd.GetDecimal(3),
                TonKho = rd.GetInt32(4)
            };
        }
    }
}
