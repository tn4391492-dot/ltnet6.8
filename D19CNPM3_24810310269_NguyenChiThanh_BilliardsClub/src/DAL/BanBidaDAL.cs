using System;
using System.Collections.Generic;
using BilliardsClub.DTO;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL
{
    public class BanBidaDAL
    {
        public List<BanBidaDTO> GetAllBan(string? loaiBanFilter = null)
        {
            var list = new List<BanBidaDTO>();
            const string sql = @"
                SELECT MaBan, TenBan, LoaiBan, GiaTheoGio, TrangThai
                FROM dbo.BanBida
                WHERE (@LoaiBan IS NULL OR @LoaiBan = N'' OR LoaiBan = @LoaiBan)
                ORDER BY MaBan";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@LoaiBan", string.IsNullOrWhiteSpace(loaiBanFilter) ? DBNull.Value : loaiBanFilter);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(MapBan(rd));
            }
            return list;
        }

        public List<BanBidaDTO> GetBanTheoTrangThai(string trangThai)
        {
            var list = new List<BanBidaDTO>();
            const string sql = @"
                SELECT MaBan, TenBan, LoaiBan, GiaTheoGio, TrangThai
                FROM dbo.BanBida
                WHERE TrangThai = @TrangThai
                ORDER BY MaBan";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TrangThai", trangThai);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(MapBan(rd));
            }
            return list;
        }

        public BanBidaDTO? GetBanById(int maBan)
        {
            const string sql = @"
                SELECT MaBan, TenBan, LoaiBan, GiaTheoGio, TrangThai
                FROM dbo.BanBida
                WHERE MaBan = @MaBan";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaBan", maBan);

            using var rd = cmd.ExecuteReader();
            return rd.Read() ? MapBan(rd) : null;
        }

        public int InsertBan(BanBidaDTO ban)
        {
            const string sql = @"
                INSERT INTO dbo.BanBida (TenBan, LoaiBan, GiaTheoGio, TrangThai)
                VALUES (@TenBan, @LoaiBan, @GiaTheoGio, @TrangThai);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TenBan", ban.TenBan.Trim());
            cmd.Parameters.AddWithValue("@LoaiBan", ban.LoaiBan.Trim());
            cmd.Parameters.AddWithValue("@GiaTheoGio", ban.GiaTheoGio);
            cmd.Parameters.AddWithValue("@TrangThai", ban.TrangThai);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void UpdateBan(BanBidaDTO ban)
        {
            const string sql = @"
                UPDATE dbo.BanBida
                SET TenBan = @TenBan, LoaiBan = @LoaiBan, GiaTheoGio = @GiaTheoGio, TrangThai = @TrangThai
                WHERE MaBan = @MaBan";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaBan", ban.MaBan);
            cmd.Parameters.AddWithValue("@TenBan", ban.TenBan.Trim());
            cmd.Parameters.AddWithValue("@LoaiBan", ban.LoaiBan.Trim());
            cmd.Parameters.AddWithValue("@GiaTheoGio", ban.GiaTheoGio);
            cmd.Parameters.AddWithValue("@TrangThai", ban.TrangThai);
            cmd.ExecuteNonQuery();
        }

        public void UpdateTrangThaiBan(int maBan, string trangThai)
        {
            const string sql = "UPDATE dbo.BanBida SET TrangThai = @TrangThai WHERE MaBan = @MaBan";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaBan", maBan);
            cmd.Parameters.AddWithValue("@TrangThai", trangThai);
            cmd.ExecuteNonQuery();
        }

        public void DeleteBan(int maBan)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();

            using (var cmdCheck = new SqlCommand("SELECT COUNT(1) FROM dbo.HoaDon WHERE MaBan = @MaBan", conn))
            {
                cmdCheck.Parameters.AddWithValue("@MaBan", maBan);
                int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                if (count > 0)
                {
                    throw new InvalidOperationException("Không thể xóa bàn đã có lịch sử hóa đơn. Bạn có thể chuyển bàn sang trạng thái 'Bảo trì'.");
                }
            }

            using var cmd = new SqlCommand("DELETE FROM dbo.BanBida WHERE MaBan = @MaBan", conn);
            cmd.Parameters.AddWithValue("@MaBan", maBan);
            cmd.ExecuteNonQuery();
        }

        private static BanBidaDTO MapBan(SqlDataReader rd)
        {
            return new BanBidaDTO
            {
                MaBan = rd.GetInt32(0),
                TenBan = rd.GetString(1),
                LoaiBan = rd.GetString(2),
                GiaTheoGio = rd.GetDecimal(3),
                TrangThai = rd.GetString(4)
            };
        }
    }
}
