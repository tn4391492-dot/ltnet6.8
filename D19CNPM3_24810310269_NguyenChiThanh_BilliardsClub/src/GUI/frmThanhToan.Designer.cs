using System;
using System.Drawing;
using System.Windows.Forms;

namespace BilliardsClub.GUI
{
    partial class frmThanhToan
    {
        private System.ComponentModel.IContainer components = null!;
        private GroupBox gbThongTinBan = null!;
        private Label lblTenBan = null!;
        private Label lblLoaiGia = null!;
        private Label lblGioVao = null!;
        private Label lblGioRa = null!;
        private Label lblThoiLuong = null!;
        private CheckBox chkLamTron15Phut = null!;

        private GroupBox gbChiTietDichVu = null!;
        private DataGridView dgvChiTiet = null!;
        private DataGridViewTextBoxColumn colTenDV = null!;
        private DataGridViewTextBoxColumn colLoaiDV = null!;
        private DataGridViewTextBoxColumn colSoLuong = null!;
        private DataGridViewTextBoxColumn colDonGia = null!;
        private DataGridViewTextBoxColumn colThanhTien = null!;

        private GroupBox gbTongKet = null!;
        private Label lblTienGio = null!;
        private Label lblTienDichVu = null!;
        private Label lblGiamGia = null!;
        private NumericUpDown nudGiamGia = null!;
        private Label lblTongThanhToan = null!;

        private Button btnXacNhanThanhToan = null!;
        private Button btnHuy = null!;
        private ErrorProvider errThanhToan = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            gbThongTinBan = new GroupBox();
            lblTenBan = new Label();
            lblLoaiGia = new Label();
            lblGioVao = new Label();
            lblGioRa = new Label();
            lblThoiLuong = new Label();
            chkLamTron15Phut = new CheckBox();

            gbChiTietDichVu = new GroupBox();
            dgvChiTiet = new DataGridView();
            colTenDV = new DataGridViewTextBoxColumn();
            colLoaiDV = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();

            gbTongKet = new GroupBox();
            lblTienGio = new Label();
            lblTienDichVu = new Label();
            lblGiamGia = new Label();
            nudGiamGia = new NumericUpDown();
            lblTongThanhToan = new Label();

            btnXacNhanThanhToan = new Button();
            btnHuy = new Button();
            errThanhToan = new ErrorProvider(components);

            gbThongTinBan.SuspendLayout();
            gbChiTietDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            gbTongKet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudGiamGia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errThanhToan).BeginInit();
            SuspendLayout();

            // gbThongTinBan
            gbThongTinBan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbThongTinBan.Controls.Add(lblTenBan);
            gbThongTinBan.Controls.Add(lblLoaiGia);
            gbThongTinBan.Controls.Add(lblGioVao);
            gbThongTinBan.Controls.Add(lblGioRa);
            gbThongTinBan.Controls.Add(lblThoiLuong);
            gbThongTinBan.Controls.Add(chkLamTron15Phut);
            gbThongTinBan.Location = new Point(12, 12);
            gbThongTinBan.Name = "gbThongTinBan";
            gbThongTinBan.Size = new Size(630, 145);
            gbThongTinBan.TabIndex = 0;
            gbThongTinBan.TabStop = false;
            gbThongTinBan.Text = "Thông tin giờ chơi";

            lblTenBan.AutoSize = true;
            lblTenBan.Font = new Font(Font, FontStyle.Bold);
            lblTenBan.Location = new Point(14, 24);
            lblTenBan.Name = "lblTenBan";
            lblTenBan.Text = "Hóa đơn #-- | Bàn: --";

            lblLoaiGia.AutoSize = true;
            lblLoaiGia.Location = new Point(14, 50);
            lblLoaiGia.Name = "lblLoaiGia";
            lblLoaiGia.Text = "Loại bàn: -- | Đơn giá giờ: --";

            lblGioVao.AutoSize = true;
            lblGioVao.Location = new Point(320, 24);
            lblGioVao.Name = "lblGioVao";
            lblGioVao.Text = "Giờ bắt đầu: --";

            lblGioRa.AutoSize = true;
            lblGioRa.Location = new Point(320, 50);
            lblGioRa.Name = "lblGioRa";
            lblGioRa.Text = "Giờ kết thúc: --";

            lblThoiLuong.AutoSize = true;
            lblThoiLuong.Location = new Point(14, 78);
            lblThoiLuong.Name = "lblThoiLuong";
            lblThoiLuong.Text = "Tổng thời gian: -- phút (Quy đổi: -- giờ)";

            chkLamTron15Phut.AutoSize = true;
            chkLamTron15Phut.Checked = true;
            chkLamTron15Phut.CheckState = CheckState.Checked;
            chkLamTron15Phut.Location = new Point(14, 108);
            chkLamTron15Phut.Name = "chkLamTron15Phut";
            chkLamTron15Phut.Text = "Làm tròn theo block 15 phút (tối thiểu 15 phút = 0.25 giờ)";
            chkLamTron15Phut.UseVisualStyleBackColor = true;
            chkLamTron15Phut.CheckedChanged += chkLamTron15Phut_CheckedChanged;

            // gbChiTietDichVu
            gbChiTietDichVu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gbChiTietDichVu.Controls.Add(dgvChiTiet);
            gbChiTietDichVu.Location = new Point(12, 165);
            gbChiTietDichVu.Name = "gbChiTietDichVu";
            gbChiTietDichVu.Padding = new Padding(8);
            gbChiTietDichVu.Size = new Size(630, 210);
            gbChiTietDichVu.TabIndex = 1;
            gbChiTietDichVu.TabStop = false;
            gbChiTietDichVu.Text = "Chi tiết đồ ăn, nước uống && phụ kiện sử dụng (trừ kho trừ Phụ kiện)";

            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.AutoGenerateColumns = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colTenDV, colLoaiDV, colSoLuong, colDonGia, colThanhTien });
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            colTenDV.DataPropertyName = "TenDV";
            colTenDV.FillWeight = 36F;
            colTenDV.HeaderText = "Tên dịch vụ";
            colTenDV.Name = "colTenDV";

            colLoaiDV.DataPropertyName = "LoaiDV";
            colLoaiDV.FillWeight = 20F;
            colLoaiDV.HeaderText = "Nhóm";
            colLoaiDV.Name = "colLoaiDV";

            colSoLuong.DataPropertyName = "SoLuong";
            colSoLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoLuong.FillWeight = 10F;
            colSoLuong.HeaderText = "SL";
            colSoLuong.Name = "colSoLuong";

            colDonGia.DataPropertyName = "DonGia";
            colDonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDonGia.DefaultCellStyle.Format = "N0";
            colDonGia.FillWeight = 17F;
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.Name = "colDonGia";

            colThanhTien.DataPropertyName = "ThanhTien";
            colThanhTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colThanhTien.DefaultCellStyle.Format = "N0";
            colThanhTien.FillWeight = 17F;
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.Name = "colThanhTien";

            // gbTongKet
            gbTongKet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gbTongKet.Controls.Add(lblTienGio);
            gbTongKet.Controls.Add(lblTienDichVu);
            gbTongKet.Controls.Add(lblGiamGia);
            gbTongKet.Controls.Add(nudGiamGia);
            gbTongKet.Controls.Add(lblTongThanhToan);
            gbTongKet.Location = new Point(12, 382);
            gbTongKet.Name = "gbTongKet";
            gbTongKet.Size = new Size(630, 118);
            gbTongKet.TabIndex = 2;
            gbTongKet.TabStop = false;
            gbTongKet.Text = "Tổng hợp Thanh toán";

            lblTienGio.AutoSize = true;
            lblTienGio.Location = new Point(14, 24);
            lblTienGio.Name = "lblTienGio";
            lblTienGio.Text = "Tiền giờ chơi: 0 đ";

            lblTienDichVu.AutoSize = true;
            lblTienDichVu.Location = new Point(14, 52);
            lblTienDichVu.Name = "lblTienDichVu";
            lblTienDichVu.Text = "Tiền dịch vụ: 0 đ";

            lblGiamGia.AutoSize = true;
            lblGiamGia.Location = new Point(320, 24);
            lblGiamGia.Name = "lblGiamGia";
            lblGiamGia.Text = "Giảm giá (đ):";

            nudGiamGia.Increment = 5000;
            nudGiamGia.Location = new Point(415, 20);
            nudGiamGia.Maximum = 100000000;
            nudGiamGia.Name = "nudGiamGia";
            nudGiamGia.Size = new Size(185, 23);
            nudGiamGia.ThousandsSeparator = true;
            nudGiamGia.ValueChanged += nudGiamGia_ValueChanged;

            lblTongThanhToan.AutoSize = true;
            lblTongThanhToan.Font = new Font(Font.FontFamily, 11F, FontStyle.Bold);
            lblTongThanhToan.Location = new Point(14, 82);
            lblTongThanhToan.Name = "lblTongThanhToan";
            lblTongThanhToan.Text = "TỔNG KHÁCH CẦN TRẢ: 0 đ";

            // Buttons
            btnXacNhanThanhToan.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnXacNhanThanhToan.Font = new Font(Font, FontStyle.Bold);
            btnXacNhanThanhToan.Location = new Point(372, 512);
            btnXacNhanThanhToan.Name = "btnXacNhanThanhToan";
            btnXacNhanThanhToan.Size = new Size(175, 36);
            btnXacNhanThanhToan.TabIndex = 3;
            btnXacNhanThanhToan.Text = "Xác nhận Thanh toán";
            btnXacNhanThanhToan.UseVisualStyleBackColor = true;
            btnXacNhanThanhToan.Click += btnXacNhanThanhToan_Click;

            btnHuy.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnHuy.DialogResult = DialogResult.Cancel;
            btnHuy.Location = new Point(555, 512);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(87, 36);
            btnHuy.TabIndex = 4;
            btnHuy.Text = "Đóng";
            btnHuy.UseVisualStyleBackColor = true;

            errThanhToan.ContainerControl = this;

            AcceptButton = btnXacNhanThanhToan;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnHuy;
            ClientSize = new Size(654, 560);
            Controls.Add(gbThongTinBan);
            Controls.Add(gbChiTietDichVu);
            Controls.Add(gbTongKet);
            Controls.Add(btnXacNhanThanhToan);
            Controls.Add(btnHuy);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmThanhToan";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Xác nhận Tính tiền & Thanh toán Hóa đơn (SqlTransaction)";
            Load += frmThanhToan_Load;

            gbThongTinBan.ResumeLayout(false);
            gbThongTinBan.PerformLayout();
            gbChiTietDichVu.ResumeLayout(false);
            gbChiTietDichVu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            gbTongKet.ResumeLayout(false);
            gbTongKet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudGiamGia).EndInit();
            ((System.ComponentModel.ISupportInitialize)errThanhToan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
