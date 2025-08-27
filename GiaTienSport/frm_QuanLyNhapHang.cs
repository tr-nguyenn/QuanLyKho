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
using Sunny.UI.Win32;

namespace GiaTienSport
{
    public partial class frm_QuanLyNhapHang : Form
    {
        // Khởi tạo đối tượng lớp PhieuNhapHangBLL
        private PhieuNhapHangBLL PNBLL = new PhieuNhapHangBLL();

        private TaiKhoanDTO _taiKhoan;
        public frm_QuanLyNhapHang(TaiKhoanDTO taiKhoan)
        {
            InitializeComponent();
            this._taiKhoan = taiKhoan;
        }

        //Hàm lấy dữ liệu từ form để tái sử dụng
        private PhieuNhapHangDTO LayDuLieuTuForm()
        {
            PhieuNhapHangDTO pn = new PhieuNhapHangDTO();
            pn.MaNhanVien = _taiKhoan.MaNhanVien;
            pn.NgayTao = dtpNgayTao.Value;
            pn.GhiChu = txtGhiChu.Text;
            if (dgv_PhieuNhap.SelectedRows.Count > 0)
            {
                pn.MaPhieu = dgv_PhieuNhap.SelectedRows[0].Cells["MaPhieu"].Value.ToString();
            }
            return pn;
        }

        // --- Hàm nạp dữ liệu ---
        private void NapDuLieu()
        {
            try
            {
                dgv_PhieuNhap.DataSource = PNBLL.GetAllPhieuNhap();
                DataGridViewHelper.DinhDangGridPhieuNhap(dgv_PhieuNhap);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Load dữ liệu lên dataGridView
        private void frm_QuanLyNhapHang_Load(object sender, EventArgs e)
        {
            NapDuLieu();
        }

        //Click lấy dữ liệu
        private void dgv_PhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                if (e.RowIndex < 0) return;

                dgv_PhieuNhap.Rows[e.RowIndex].Selected = true;
                DataGridViewRow row = dgv_PhieuNhap.SelectedRows[0];

                dtpNgayTao.Text = row.Cells[3].Value.ToString();
                txtGhiChu.Text = row.Cells[4].Value.ToString();

                // Kiểm tra quyền sửa/xóa
                string maNhanVienTaoPhieu = row.Cells["MaNhanVien"].Value.ToString();
                bool coQuyen = _taiKhoan.VaiTro || maNhanVienTaoPhieu == _taiKhoan.MaNhanVien;

                // Chỉ bật nút nếu có quyền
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
            PhieuNhapHangDTO pn = LayDuLieuTuForm();
            string result = PNBLL.ThemPhieuNhap(pn);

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
            PhieuNhapHangDTO pn = LayDuLieuTuForm();
            string result = PNBLL.UpdatePhieuNhap(pn);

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
            PhieuNhapHangDTO pn = LayDuLieuTuForm();
            string result = PNBLL.DeletePhieuNhap(pn);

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
            txtGhiChu.Clear();
            txtTimKiem.Clear();
            dtpNgayTao.Value = DateTime.Now;

            // Bỏ chọn dòng trong DataGridView nếu có
            dgv_PhieuNhap.ClearSelection();

            //Load lại dataGridView
            NapDuLieu();
        }

        //btn tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            try
            {
                dgv_PhieuNhap.DataSource = PNBLL.SeachPhieuNhap(tuKhoa);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Double click để mở chi tiết phiếu nhập hàng
        private void dgv_PhieuNhap_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maPhieu = dgv_PhieuNhap.Rows[e.RowIndex].Cells["MaPhieu"].Value.ToString();
                string maNhanVienTaoPhieu = dgv_PhieuNhap.Rows[e.RowIndex].Cells["MaNhanVien"].Value.ToString();

                // Nếu không phải admin và không phải người tạo phiếu thì cấm truy cập
                if (!_taiKhoan.VaiTro && maNhanVienTaoPhieu != _taiKhoan.MaNhanVien)
                {
                    MessageBox.Show("Bạn không có quyền xem hoặc chỉnh sửa phiếu này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Mở Form Chi Tiết Phiếu
                frm_ChiTietPhieuNhapHang frm = new frm_ChiTietPhieuNhapHang(maPhieu);
                frm.ShowDialog();
            }
        }
    }
}
