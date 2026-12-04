using System;

namespace BilliardsClub.DTO
{
    public class BanBidaDTO
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public string LoaiBan { get; set; } = string.Empty;
        public decimal GiaTheoGio { get; set; }
        public string TrangThai { get; set; } = "Trống";
    }
}
