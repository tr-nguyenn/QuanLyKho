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
    public partial class frm_QuanLyKhachHang : Form
    {
        // Khởi tạo đối tượng lớp KhachHangBLL
        private KhachHangBLL KHBLL = new KhachHangBLL();
        public frm_QuanLyKhachHang()
        {
            InitializeComponent();
        }

        //Hàm lấy dữ liệu từ form để tái sử dụng
        private KhachHangDTO LayDuLieuTuForm()
        {
            KhachHangDTO kh = new KhachHangDTO();
            kh.TenKhachHang = txtHoVaTen.Text;
            kh.SoDienThoai = txtSoDienThoai.Text;
            kh.DiaChi = txtDiaChi.Text;
            if (dgv_KhachHang.SelectedRows.Count > 0)
            {
                kh.MaKhachHang = dgv_KhachHang.SelectedRows[0].Cells["MaKhachHang"].Value.ToString();
            }
            return kh;
        }

        // --- Hàm nạp dữ liệu ---
        private void NapDuLieu()
        {
            try
            {
                dgv_KhachHang.DataSource = KHBLL.GetALLKhachHang();
                DataGridViewHelper.DinhDangGridKhachHang(dgv_KhachHang); //Gọi hàm định dạng DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Load dữ liệu lên dataGridView
        private void frm_QuanLyKhachHang_Load(object sender, EventArgs e)
        {
            NapDuLieu();
        }

        //Click dữ liệu đổ lên 
        private void dgv_KhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                dgv_KhachHang.Rows[e.RowIndex].Selected = true;
                DataGridViewRow row = dgv_KhachHang.SelectedRows[0];
                txtHoVaTen.Text = row.Cells[1].Value.ToString();
                txtSoDienThoai.Text = row.Cells[2].Value.ToString();
                txtDiaChi.Text = row.Cells[3].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không tải được dữ liệu: " + ex, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //btn Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            KhachHangDTO kh = LayDuLieuTuForm();
            string result = KHBLL.ThemKhachHang(kh);

            if (result == "OK")
            {
                MessageBox.Show("Thêm nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NapDuLieu();
            }
            else
            {
                MessageBox.Show(result, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //btn Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            KhachHangDTO kh = LayDuLieuTuForm();
            string result = KHBLL.UpdateKhachHang(kh);

            if (result == "OK")
            {
                MessageBox.Show("Cập nhật nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NapDuLieu();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //btn Xoá
        private void btnXoa_Click(object sender, EventArgs e)
        {
            KhachHangDTO kh = LayDuLieuTuForm();
            string result = KHBLL.DeleteKhachHang(kh);

            if (result == "OK")
            {
                MessageBox.Show("Xoá nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NapDuLieu();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //btn Tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            try
            {
                dgv_KhachHang.DataSource = KHBLL.SeachKhachHang(tuKhoa);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //btn Làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa trắng các ô nhập
            txtHoVaTen.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
            txtTimKiem.Clear();

            // Bỏ chọn dòng trong DataGridView nếu có
            dgv_KhachHang.ClearSelection();

            //Load lại dataGridView
            NapDuLieu();
        }
    }
}
