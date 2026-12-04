using System;
using System.Windows.Forms;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmQuanLyMenu : Form
    {
        private readonly MenuDichVuBUS _menuBus = new MenuDichVuBUS();
        private readonly BanBidaBUS _banBus = new BanBidaBUS();

        public frmQuanLyMenu()
        {
            InitializeComponent();
        }

        private void frmQuanLyMenu_Load(object? sender, EventArgs e)
        {
            cboLoaiDV.Items.Clear();
            cboLoaiDV.Items.AddRange(new object[] { "Đồ uống", "Đồ ăn", "Phụ kiện" });
            cboLoaiDV.SelectedIndex = 0;

            cboLocLoaiDV.Items.Clear();
            cboLocLoaiDV.Items.AddRange(new object[] { "Tất cả", "Đồ uống", "Đồ ăn", "Phụ kiện" });
            cboLocLoaiDV.SelectedIndex = 0;

            cboLoaiBan.Items.Clear();
            cboLoaiBan.Items.AddRange(new object[] { "Pool (Lỗ)", "Carom (Phăng)", "Snooker" });
            cboLoaiBan.SelectedIndex = 0;

            cboTrangThai.Items.Clear();
            cboTrangThai.Items.AddRange(new object[] { "Trống", "Bảo trì" });
            cboTrangThai.SelectedIndex = 0;

            LoadMenuGrid();
            LoadBanGrid();
        }

        private void LoadMenuGrid()
        {
            string? loaiFilter = cboLocLoaiDV.SelectedIndex <= 0 ? null : cboLocLoaiDV.SelectedItem?.ToString();
            dgvMenu.DataSource = _menuBus.LayDanhSachMenu(txtTimDV.Text, loaiFilter);
        }

        private void LoadBanGrid()
        {
            dgvBan.DataSource = _banBus.LayTatCaBan();
        }

        private void dgvMenu_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow?.DataBoundItem is MenuDichVuDTO item)
            {
                txtMaDV.Text = item.MaDV.ToString();
                txtTenDV.Text = item.TenDV;
                cboLoaiDV.SelectedItem = item.LoaiDV;
                nudDonGia.Value = Math.Clamp(item.DonGia, nudDonGia.Minimum, nudDonGia.Maximum);
                nudTonKho.Value = Math.Clamp(item.TonKho, nudTonKho.Minimum, nudTonKho.Maximum);
            }
        }

        private void btnTimDV_Click(object? sender, EventArgs e) => LoadMenuGrid();

        private void btnMoiDV_Click(object? sender, EventArgs e)
        {
            errQL.Clear();
            txtMaDV.Clear();
            txtTenDV.Clear();
            cboLoaiDV.SelectedIndex = 0;
            nudDonGia.Value = 15000;
            nudTonKho.Value = 10;
            txtTimDV.Clear();
            cboLocLoaiDV.SelectedIndex = 0;
            LoadMenuGrid();
        }

        private bool ValidateMenuInputs()
        {
            errQL.Clear();
            bool valid = true;
            if (string.IsNullOrWhiteSpace(txtTenDV.Text))
            {
                errQL.SetError(txtTenDV, "Tên dịch vụ không được để trống.");
                valid = false;
            }
            if (nudDonGia.Value <= 0)
            {
                errQL.SetError(nudDonGia, "Đơn giá phải lớn hơn 0.");
                valid = false;
            }
            return valid;
        }

        private void btnThemDV_Click(object? sender, EventArgs e)
        {
            if (!ValidateMenuInputs()) return;
            try
            {
                var item = new MenuDichVuDTO
                {
                    TenDV = txtTenDV.Text.Trim(),
                    LoaiDV = cboLoaiDV.SelectedItem?.ToString() ?? "Đồ uống",
                    DonGia = nudDonGia.Value,
                    TonKho = (int)nudTonKho.Value
                };
                _menuBus.ThemDichVu(item);
                LoadMenuGrid();
                MessageBox.Show("Thêm dịch vụ mới thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi thêm dịch vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSuaDV_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaDV.Text, out int maDV))
            {
                MessageBox.Show("Vui lòng chọn dịch vụ trên danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidateMenuInputs()) return;
            try
            {
                var item = new MenuDichVuDTO
                {
                    MaDV = maDV,
                    TenDV = txtTenDV.Text.Trim(),
                    LoaiDV = cboLoaiDV.SelectedItem?.ToString() ?? "Đồ uống",
                    DonGia = nudDonGia.Value,
                    TonKho = (int)nudTonKho.Value
                };
                _menuBus.CapNhatDichVu(item);
                LoadMenuGrid();
                MessageBox.Show("Cập nhật dịch vụ thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoaDV_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaDV.Text, out int maDV)) return;
            if (MessageBox.Show("Bạn có chắc muốn xóa dịch vụ đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                _menuBus.XoaDichVu(maDV);
                btnMoiDV_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvBan_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvBan.CurrentRow?.DataBoundItem is BanBidaDTO ban)
            {
                txtMaBan.Text = ban.MaBan.ToString();
                txtTenBan.Text = ban.TenBan;
                cboLoaiBan.SelectedItem = ban.LoaiBan;
                nudGiaGio.Value = Math.Clamp(ban.GiaTheoGio, nudGiaGio.Minimum, nudGiaGio.Maximum);
                if (ban.TrangThai == "Đang chơi")
                {
                    cboTrangThai.Enabled = false;
                }
                else
                {
                    cboTrangThai.Enabled = true;
                    cboTrangThai.SelectedItem = ban.TrangThai;
                }
            }
        }

        private void btnMoiBan_Click(object? sender, EventArgs e)
        {
            errQL.Clear();
            txtMaBan.Clear();
            txtTenBan.Clear();
            cboLoaiBan.SelectedIndex = 0;
            nudGiaGio.Value = 60000;
            cboTrangThai.Enabled = true;
            cboTrangThai.SelectedIndex = 0;
            LoadBanGrid();
        }

        private void btnThemBan_Click(object? sender, EventArgs e)
        {
            errQL.Clear();
            if (string.IsNullOrWhiteSpace(txtTenBan.Text))
            {
                errQL.SetError(txtTenBan, "Tên bàn không được để trống.");
                return;
            }
            try
            {
                var ban = new BanBidaDTO
                {
                    TenBan = txtTenBan.Text.Trim(),
                    LoaiBan = cboLoaiBan.SelectedItem?.ToString() ?? "Pool (Lỗ)",
                    GiaTheoGio = nudGiaGio.Value,
                    TrangThai = cboTrangThai.SelectedItem?.ToString() ?? "Trống"
                };
                _banBus.ThemBan(ban);
                LoadBanGrid();
                MessageBox.Show("Thêm bàn bida thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi thêm bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSuaBan_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaBan.Text, out int maBan)) return;
            errQL.Clear();
            if (string.IsNullOrWhiteSpace(txtTenBan.Text))
            {
                errQL.SetError(txtTenBan, "Tên bàn không được để trống.");
                return;
            }
            try
            {
                var current = _banBus.LayBanTheoMa(maBan);
                string trangThai = current?.TrangThai == "Đang chơi"
                    ? "Đang chơi"
                    : (cboTrangThai.SelectedItem?.ToString() ?? "Trống");

                var ban = new BanBidaDTO
                {
                    MaBan = maBan,
                    TenBan = txtTenBan.Text.Trim(),
                    LoaiBan = cboLoaiBan.SelectedItem?.ToString() ?? "Pool (Lỗ)",
                    GiaTheoGio = nudGiaGio.Value,
                    TrangThai = trangThai
                };
                _banBus.CapNhatBan(ban);
                LoadBanGrid();
                MessageBox.Show("Cập nhật thông tin bàn thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cập nhật bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoaBan_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaBan.Text, out int maBan)) return;
            if (MessageBox.Show("Bạn có chắc muốn xóa bàn bida này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                _banBus.XoaBan(maBan);
                btnMoiBan_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
