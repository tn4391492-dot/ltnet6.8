using System;
using System.Collections.Generic;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class MenuDichVuBUS
    {
        private readonly MenuDichVuDAL _dal = new MenuDichVuDAL();

        public List<MenuDichVuDTO> LayDanhSachMenu(string? tuKhoa = null, string? loaiDV = null)
            => _dal.GetAllMenu(tuKhoa, loaiDV);

        public MenuDichVuDTO? LayTheoMa(int maDV) => _dal.GetMenuById(maDV);

        public int ThemDichVu(MenuDichVuDTO item)
        {
            Validate(item);
            return _dal.InsertMenu(item);
        }

        public void CapNhatDichVu(MenuDichVuDTO item)
        {
            if (item.MaDV <= 0) throw new ArgumentException("Mã dịch vụ không hợp lệ.");
            Validate(item);
            _dal.UpdateMenu(item);
        }

        public void XoaDichVu(int maDV)
        {
            if (maDV <= 0) throw new ArgumentException("Mã dịch vụ không hợp lệ.");
            _dal.DeleteMenu(maDV);
        }

        private static void Validate(MenuDichVuDTO item)
        {
            if (string.IsNullOrWhiteSpace(item.TenDV))
                throw new ArgumentException("Tên dịch vụ / món không được để trống.");
            if (string.IsNullOrWhiteSpace(item.LoaiDV))
                throw new ArgumentException("Vui lòng chọn loại dịch vụ.");
            if (item.DonGia < 0)
                throw new ArgumentException("Đơn giá không được âm.");
            if (item.TonKho < 0)
                throw new ArgumentException("Số lượng tồn kho không được âm.");
        }
    }
}
