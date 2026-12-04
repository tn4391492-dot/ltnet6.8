using System;
using System.Collections.Generic;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class BanBidaBUS
    {
        private readonly BanBidaDAL _dal = new BanBidaDAL();

        public List<BanBidaDTO> LayTatCaBan(string? loaiBanFilter = null) => _dal.GetAllBan(loaiBanFilter);

        public List<BanBidaDTO> LayBanTrong() => _dal.GetBanTheoTrangThai("Trống");

        public BanBidaDTO? LayBanTheoMa(int maBan) => _dal.GetBanById(maBan);

        public int ThemBan(BanBidaDTO ban)
        {
            ValidateBan(ban);
            return _dal.InsertBan(ban);
        }

        public void CapNhatBan(BanBidaDTO ban)
        {
            if (ban.MaBan <= 0) throw new ArgumentException("Mã bàn không hợp lệ.");
            ValidateBan(ban);
            _dal.UpdateBan(ban);
        }

        public void CapNhatTrangThaiBaoTri(int maBan, bool baoTri)
        {
            var ban = _dal.GetBanById(maBan) ?? throw new InvalidOperationException("Không tìm thấy bàn bida.");
            if (ban.TrangThai == "Đang chơi")
            {
                throw new InvalidOperationException("Bàn đang có khách chơi, không thể chuyển sang trạng thái Bảo trì.");
            }
            _dal.UpdateTrangThaiBan(maBan, baoTri ? "Bảo trì" : "Trống");
        }

        public void XoaBan(int maBan)
        {
            if (maBan <= 0) throw new ArgumentException("Mã bàn không hợp lệ.");
            _dal.DeleteBan(maBan);
        }

        private static void ValidateBan(BanBidaDTO ban)
        {
            if (string.IsNullOrWhiteSpace(ban.TenBan))
                throw new ArgumentException("Tên bàn không được để trống.");
            if (string.IsNullOrWhiteSpace(ban.LoaiBan))
                throw new ArgumentException("Loại bàn không được để trống.");
            if (ban.GiaTheoGio <= 0)
                throw new ArgumentException("Giá theo giờ phải lớn hơn 0.");
        }
    }
}
