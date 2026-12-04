using System;
using System.Collections.Generic;
using System.Data;
using BilliardsClub.DTO;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL
{
    public class HoaDonDAL
    {
        public Dictionary<int, DateTime> GetThoiGianMoBanDangChoi()
        {
            var result = new Dictionary<int, DateTime>();
            const string sql = @"
                SELECT MaBan, MAX(GioBatDau) AS GioBatDau
                FROM dbo.HoaDon
                WHERE TrangThai = 0
                GROUP BY MaBan";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                result[rd.GetInt32(0)] = rd.GetDateTime(1);
            }
            return result;
        }

        public HoaDonDTO? GetHoaDonDangMoTheoBan(int maBan)
        {
            const string sql = @"
                SELECT TOP 1 hd.MaHD, hd.MaBan, hd.GioBatDau, hd.GioKetThuc,
                       hd.TienGioChoi, hd.TienDichVu, hd.GiamGia, hd.TrangThai,
                       b.TenBan, b.LoaiBan, b.GiaTheoGio
                FROM dbo.HoaDon hd
                INNER JOIN dbo.BanBida b ON hd.MaBan = b.MaBan
                WHERE hd.MaBan = @MaBan AND hd.TrangThai = 0
                ORDER BY hd.MaHD DESC";

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaBan", maBan);

            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return null;

            return new HoaDonDTO
            {
                MaHD = rd.GetInt32(0),
                MaBan = rd.GetInt32(1),
                GioBatDau = rd.GetDateTime(2),
                GioKetThuc = rd.IsDBNull(3) ? null : rd.GetDateTime(3),
                TienGioChoi = rd.GetDecimal(4),
                TienDichVu = rd.GetDecimal(5),
                GiamGia = rd.GetDecimal(6),
                TrangThai = rd.GetBoolean(7),
                TenBan = rd.GetString(8),
                LoaiBan = rd.GetString(9),
                GiaTheoGio = rd.GetDecimal(10)
            };
        }

        public int MoBan(int maBan)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using SqlTransaction trans = conn.BeginTransaction();
            try
            {
                using (var cmdCheck = new SqlCommand("SELECT TrangThai FROM dbo.BanBida WHERE MaBan = @MaBan", conn, trans))
                {
                    cmdCheck.Parameters.AddWithValue("@MaBan", maBan);
                    string? status = cmdCheck.ExecuteScalar()?.ToString();
                    if (status != "Trống")
                    {
                        throw new InvalidOperationException($"Bàn hiện đang ở trạng thái '{status}', không thể mở bàn mới.");
                    }
                }

                int maHD;
                using (var cmdInsert = new SqlCommand(@"
                    INSERT INTO dbo.HoaDon (MaBan, GioBatDau, TienGioChoi, TienDichVu, GiamGia, TrangThai)
                    VALUES (@MaBan, GETDATE(), 0, 0, 0, 0);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, trans))
                {
                    cmdInsert.Parameters.AddWithValue("@MaBan", maBan);
                    maHD = Convert.ToInt32(cmdInsert.ExecuteScalar());
                }

                using (var cmdUpdateBan = new SqlCommand(
                    "UPDATE dbo.BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBan", conn, trans))
                {
                    cmdUpdateBan.Parameters.AddWithValue("@MaBan", maBan);
                    cmdUpdateBan.ExecuteNonQuery();
                }

                trans.Commit();
                return maHD;
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public void ChuyenBan(int maHD, int maBanCu, int maBanMoi)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using SqlTransaction trans = conn.BeginTransaction();
            try
            {
                using (var cmdCheckNew = new SqlCommand("SELECT TrangThai FROM dbo.BanBida WHERE MaBan = @MaBanMoi", conn, trans))
                {
                    cmdCheckNew.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                    string? status = cmdCheckNew.ExecuteScalar()?.ToString();
                    if (status != "Trống")
                    {
                        throw new InvalidOperationException("Bàn đích không ở trạng thái 'Trống'.");
                    }
                }

                using (var cmdUpdateHd = new SqlCommand(
                    "UPDATE dbo.HoaDon SET MaBan = @MaBanMoi WHERE MaHD = @MaHD AND MaBan = @MaBanCu AND TrangThai = 0",
                    conn, trans))
                {
                    cmdUpdateHd.Parameters.AddWithValue("@MaHD", maHD);
                    cmdUpdateHd.Parameters.AddWithValue("@MaBanCu", maBanCu);
                    cmdUpdateHd.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                    int rows = cmdUpdateHd.ExecuteNonQuery();
                    if (rows == 0)
                    {
                        throw new InvalidOperationException("Không tìm thấy hóa đơn đang mở để chuyển bàn.");
                    }
                }

                using (var cmdOld = new SqlCommand("UPDATE dbo.BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBanCu", conn, trans))
                {
                    cmdOld.Parameters.AddWithValue("@MaBanCu", maBanCu);
                    cmdOld.ExecuteNonQuery();
                }

                using (var cmdNew = new SqlCommand("UPDATE dbo.BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBanMoi", conn, trans))
                {
                    cmdNew.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                    cmdNew.ExecuteNonQuery();
                }

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Nạp chi tiết hóa đơn theo mô hình ngắt kết nối (SqlDataAdapter + DataTable).
        /// </summary>
        public DataTable GetChiTietHoaDonTable(int maHD)
        {
            const string sql = @"
                SELECT ct.MaHD, ct.MaDV, m.TenDV, m.LoaiDV, ct.SoLuong, ct.DonGia,
                       CAST(ct.SoLuong * ct.DonGia AS DECIMAL(18,2)) AS ThanhTien
                FROM dbo.ChiTietHoaDon ct
                INNER JOIN dbo.MenuDichVu m ON ct.MaDV = m.MaDV
                WHERE ct.MaHD = @MaHD
                ORDER BY m.TenDV";

            using var conn = DBConnection.GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", maHD);

            using var adapter = new SqlDataAdapter(cmd);
            var dt = new DataTable("ChiTietHoaDon");
            adapter.Fill(dt);

            if (dt.Columns.Contains("MaHD") && dt.Columns.Contains("MaDV"))
            {
                dt.PrimaryKey = new[] { dt.Columns["MaHD"]!, dt.Columns["MaDV"]! };
            }
            return dt;
        }

        /// <summary>
        /// Đồng bộ thay đổi trên DataTable (Added/Modified/Deleted) xuống ChiTietHoaDon qua SqlDataAdapter trong SqlTransaction.
        /// </summary>
        public decimal LuuThayDoiChiTietDisconnected(int maHD, DataTable dtChiTiet)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using SqlTransaction trans = conn.BeginTransaction();
            try
            {
                using var adapter = new SqlDataAdapter();

                var insertCmd = new SqlCommand(
                    "INSERT INTO dbo.ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES (@MaHD, @MaDV, @SoLuong, @DonGia)",
                    conn, trans);
                insertCmd.Parameters.Add("@MaHD", SqlDbType.Int, 0, "MaHD");
                insertCmd.Parameters.Add("@MaDV", SqlDbType.Int, 0, "MaDV");
                insertCmd.Parameters.Add("@SoLuong", SqlDbType.Int, 0, "SoLuong");
                insertCmd.Parameters.Add("@DonGia", SqlDbType.Decimal, 0, "DonGia");
                adapter.InsertCommand = insertCmd;

                var updateCmd = new SqlCommand(
                    "UPDATE dbo.ChiTietHoaDon SET SoLuong = @SoLuong, DonGia = @DonGia WHERE MaHD = @MaHD AND MaDV = @MaDV",
                    conn, trans);
                updateCmd.Parameters.Add("@SoLuong", SqlDbType.Int, 0, "SoLuong");
                updateCmd.Parameters.Add("@DonGia", SqlDbType.Decimal, 0, "DonGia");
                updateCmd.Parameters.Add("@MaHD", SqlDbType.Int, 0, "MaHD").SourceVersion = DataRowVersion.Original;
                updateCmd.Parameters.Add("@MaDV", SqlDbType.Int, 0, "MaDV").SourceVersion = DataRowVersion.Original;
                adapter.UpdateCommand = updateCmd;

                var deleteCmd = new SqlCommand(
                    "DELETE FROM dbo.ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV",
                    conn, trans);
                deleteCmd.Parameters.Add("@MaHD", SqlDbType.Int, 0, "MaHD").SourceVersion = DataRowVersion.Original;
                deleteCmd.Parameters.Add("@MaDV", SqlDbType.Int, 0, "MaDV").SourceVersion = DataRowVersion.Original;
                adapter.DeleteCommand = deleteCmd;

                adapter.Update(dtChiTiet);

                decimal tienDichVu;
                using (var cmdSum = new SqlCommand(@"
                    SELECT ISNULL(SUM(SoLuong * DonGia), 0)
                    FROM dbo.ChiTietHoaDon
                    WHERE MaHD = @MaHD", conn, trans))
                {
                    cmdSum.Parameters.AddWithValue("@MaHD", maHD);
                    tienDichVu = Convert.ToDecimal(cmdSum.ExecuteScalar());
                }

                using (var cmdUpdateHd = new SqlCommand(
                    "UPDATE dbo.HoaDon SET TienDichVu = @TienDichVu WHERE MaHD = @MaHD", conn, trans))
                {
                    cmdUpdateHd.Parameters.AddWithValue("@TienDichVu", tienDichVu);
                    cmdUpdateHd.Parameters.AddWithValue("@MaHD", maHD);
                    cmdUpdateHd.ExecuteNonQuery();
                }

                trans.Commit();
                dtChiTiet.AcceptChanges();
                return tienDichVu;
            }
            catch
            {
                trans.Rollback();
                dtChiTiet.RejectChanges();
                throw;
            }
        }

        /// <summary>
        /// Thực thi thanh toán hóa đơn nguyên tử bằng SqlTransaction:
        /// 1. Cập nhật HoaDon (GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai = 1)
        /// 2. Trừ tồn kho MenuDichVu (bỏ qua LoaiDV = N'Phụ kiện')
        /// 3. Cập nhật BanBida.TrangThai = N'Trống'
        /// </summary>
        public void ThanhToanHoaDon(int maHD, int maBan, DateTime gioKetThuc, decimal tienGioChoi, decimal tienDichVu, decimal giamGia)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using SqlTransaction trans = conn.BeginTransaction();
            try
            {
                using (var cmdHd = new SqlCommand(@"
                    UPDATE dbo.HoaDon
                    SET GioKetThuc = @GioKetThuc,
                        TienGioChoi = @TienGioChoi,
                        TienDichVu = @TienDichVu,
                        GiamGia = @GiamGia,
                        TrangThai = 1
                    WHERE MaHD = @MaHD AND TrangThai = 0", conn, trans))
                {
                    cmdHd.Parameters.AddWithValue("@GioKetThuc", gioKetThuc);
                    cmdHd.Parameters.AddWithValue("@TienGioChoi", tienGioChoi);
                    cmdHd.Parameters.AddWithValue("@TienDichVu", tienDichVu);
                    cmdHd.Parameters.AddWithValue("@GiamGia", giamGia);
                    cmdHd.Parameters.AddWithValue("@MaHD", maHD);

                    int affected = cmdHd.ExecuteNonQuery();
                    if (affected == 0)
                    {
                        throw new InvalidOperationException("Hóa đơn không tồn tại hoặc đã được thanh toán trước đó.");
                    }
                }

                var itemsToDeduct = new List<(int MaDV, string TenDV, string LoaiDV, int SoLuong, int TonKho)>();
                using (var cmdItems = new SqlCommand(@"
                    SELECT ct.MaDV, m.TenDV, m.LoaiDV, ct.SoLuong, m.TonKho
                    FROM dbo.ChiTietHoaDon ct
                    INNER JOIN dbo.MenuDichVu m ON ct.MaDV = m.MaDV
                    WHERE ct.MaHD = @MaHD", conn, trans))
                {
                    cmdItems.Parameters.AddWithValue("@MaHD", maHD);
                    using var rd = cmdItems.ExecuteReader();
                    while (rd.Read())
                    {
                        itemsToDeduct.Add((rd.GetInt32(0), rd.GetString(1), rd.GetString(2), rd.GetInt32(3), rd.GetInt32(4)));
                    }
                }

                foreach (var item in itemsToDeduct)
                {
                    // Bỏ qua bước trừ kho nếu LoaiDV là Phụ kiện (như thuê gậy, phấn bida)
                    if (string.Equals(item.LoaiDV, "Phụ kiện", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (item.TonKho < item.SoLuong)
                    {
                        throw new InvalidOperationException(
                            $"Mặt hàng '{item.TenDV}' chỉ còn tồn {item.TonKho}, không đủ để trừ {item.SoLuong}. Giao dịch đã được Rollback.");
                    }

                    using var cmdDeduct = new SqlCommand(
                        "UPDATE dbo.MenuDichVu SET TonKho = TonKho - @SoLuong WHERE MaDV = @MaDV", conn, trans);
                    cmdDeduct.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                    cmdDeduct.Parameters.AddWithValue("@MaDV", item.MaDV);
                    cmdDeduct.ExecuteNonQuery();
                }

                using (var cmdBan = new SqlCommand(
                    "UPDATE dbo.BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBan", conn, trans))
                {
                    cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                    cmdBan.ExecuteNonQuery();
                }

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }
    }
}
