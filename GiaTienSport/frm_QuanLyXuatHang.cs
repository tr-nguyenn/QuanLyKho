using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DTO;
using Helpers;

namespace GiaTienSport
{
    public partial class frm_QuanLyXuatHang : Form
    {
        // Khởi tạo đối tượng lớp PhieuXuatHangBLL
        private PhieuXuatHangBLL PXHBLL = new PhieuXuatHangBLL();

        private TaiKhoanDTO _taiKhoan;
        public frm_QuanLyXuatHang(TaiKhoanDTO taiKhoan)
        {
            InitializeComponent();
            this._taiKhoan = taiKhoan;
        }

        //Hàm lấy dữ liệu từ form để tái sử dụng
        private PhieuXuatHangDTO LayDuLieuTuForm()
        {
            PhieuXuatHangDTO px = new PhieuXuatHangDTO();
            px.MaNhanVien = _taiKhoan.MaNhanVien;
            px.MaKhachHang = cboKhachHang.SelectedValue?.ToString();
            px.NgayTao = dtpNgayTao.Value;
            px.GhiChu = txtGhiChu.Text;
            if (dgv_PhieuXuatHang.SelectedRows.Count > 0)
            {
                px.MaPhieu = dgv_PhieuXuatHang.SelectedRows[0].Cells["MaPhieu"].Value.ToString();
            }
            return px;
        }

        //Load cboKhachHang
        private void LoadCboKhachHang()
        {
            KhachHangBLL kh = new KhachHangBLL();
            DataTable dt = kh.GetALLKhachHang(); // Đúng dữ liệu khách hàng
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDown; // Cho phép gõ
            cboKhachHang.DataSource = dt;
            cboKhachHang.DisplayMember = "TenKhachHang";
            cboKhachHang.ValueMember = "MaKhachHang";
            cboKhachHang.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboKhachHang.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboKhachHang.SelectedIndex = -1;
        }

        // --- Hàm nạp dữ liệu ---
        private void NapDuLieu()
        {
            try
            {
                dgv_PhieuXuatHang.DataSource = PXHBLL.GetAllPhieuXuat();
                DataGridViewHelper.DinhDangGridPhieuXuatHang(dgv_PhieuXuatHang);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Load dữ liệu lên dataGridView
        private void frm_QuanLyXuatHang_Load(object sender, EventArgs e)
        {
            LoadCboKhachHang();
            NapDuLieu();
        }

        //Click lấy dữ liệu
        private void dgv_PhieuXuatHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                dgv_PhieuXuatHang.Rows[e.RowIndex].Selected = true;
                DataGridViewRow row = dgv_PhieuXuatHang.SelectedRows[0];

                dtpNgayTao.Text = row.Cells["NgayTao"].Value.ToString();
                txtGhiChu.Text = row.Cells["GhiChu"].Value.ToString();
                cboKhachHang.SelectedValue = row.Cells["MaKhachHang"].Value.ToString();

                // Kiểm tra quyền để bật/tắt nút
                string maNhanVienTaoPhieu = row.Cells["MaNhanVien"].Value.ToString();
                bool coQuyen = _taiKhoan.VaiTro || maNhanVienTaoPhieu == _taiKhoan.MaNhanVien;

                btnSua.Enabled = coQuyen;
                btnXoa.Enabled = coQuyen;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không tải được dữ liệu: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //btn tạo phiếu
        private void btnThem_Click(object sender, EventArgs e)
        {
            PhieuXuatHangDTO px = LayDuLieuTuForm();
            string result = PXHBLL.ThemPhieuXuat(px);

            if (result == "OK")
            {
                MessageBox.Show("Thêm sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NapDuLieu();
            }
            else
            {
                MessageBox.Show(result, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //btn sửa phiếu
        private void btnSua_Click(object sender, EventArgs e)
        {
            PhieuXuatHangDTO px = LayDuLieuTuForm();
            string result = PXHBLL.UpdatePhieuXuat(px);

            if (result == "OK")
            {
                MessageBox.Show("Cập nhật sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NapDuLieu();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //btn xoá phiếu
        private void btnXoa_Click(object sender, EventArgs e)
        {
            PhieuXuatHangDTO px = LayDuLieuTuForm();
            string result = PXHBLL.DeletePhieuXuat(px);

            if (result == "OK")
            {
                MessageBox.Show("Xoá sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NapDuLieu();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //btn làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa trắng các ô nhập
            cboKhachHang.SelectedIndex = -1;
            txtGhiChu.Clear();
            txtTimKiem.Clear();
            dtpNgayTao.Value = DateTime.Now;

            // Bỏ chọn dòng trong DataGridView nếu có
            dgv_PhieuXuatHang.ClearSelection();

            //Load lại dataGridView
            NapDuLieu();
        }

        //btn Tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            try
            {
                dgv_PhieuXuatHang.DataSource = PXHBLL.SeachPhieuXuat(tuKhoa);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Double click để mở chi tiết phiếu xuất hàng
        private void dgv_PhieuXuatHang_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maPhieu = dgv_PhieuXuatHang.Rows[e.RowIndex].Cells["MaPhieu"].Value.ToString();
                string maNhanVienTaoPhieu = dgv_PhieuXuatHang.Rows[e.RowIndex].Cells["MaNhanVien"].Value.ToString();

                // Nếu không phải admin và không phải người tạo phiếu thì cấm truy cập
                if (!_taiKhoan.VaiTro && maNhanVienTaoPhieu != _taiKhoan.MaNhanVien)
                {
                    MessageBox.Show("Bạn không có quyền xem hoặc chỉnh sửa phiếu này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Mở Form Chi Tiết Phiếu
                frm_ChiTietPhieuXuatHang frm = new frm_ChiTietPhieuXuatHang(maPhieu);
                frm.ShowDialog();
            }
        }
    }
}
