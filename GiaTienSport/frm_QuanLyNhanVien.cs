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
    public partial class frm_QuanLyNhanVien : Form
    {
        // Khởi tạo đối tượng lớp NhanVienBLL
        private NhanVienBLL NVBLL = new NhanVienBLL();
        public frm_QuanLyNhanVien()
        {
            InitializeComponent();
        }

        //Hàm lấy dữ liệu từ form để tái sử dụng
        private NhanVienDTO LayDuLieuTuForm()
        {
            NhanVienDTO nv = new NhanVienDTO();
            nv.HoTen = txtHoVaTen.Text;
            nv.Email = txtEmail.Text;
            nv.MatKhau = txtMatKhau.Text;
            nv.VaiTro = rdoQuanLy.Checked;
            nv.TrangThai = rdoHoatDong.Checked;
            if (dgvDSNhanVien.SelectedRows.Count > 0)
            {
                nv.MaNhanVien = dgvDSNhanVien.SelectedRows[0].Cells["MaNhanVien"].Value.ToString();
            }
            return nv;
        }

        // --- Hàm nạp dữ liệu ---
        private void NapDuLieu()
        {
            try
            {
                dgvDSNhanVien.DataSource = NVBLL.GetALLNhanVien();
                DataGridViewHelper.DinhDangGridNhanVien(dgvDSNhanVien); //Gọi hàm định dạng DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Load dữ liệu lên dataGridView
        private void frm_QuanLyNhanVien_Load(object sender, EventArgs e)
        {
            NapDuLieu();
        }

        // Click dữ liệu đổ lên form
        private void dgvDSNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                dgvDSNhanVien.Rows[e.RowIndex].Selected = true;
                DataGridViewRow row = dgvDSNhanVien.SelectedRows[0];
                txtHoVaTen.Text = row.Cells[1].Value.ToString();
                txtEmail.Text = row.Cells[2].Value.ToString();
                txtMatKhau.Text = row.Cells[3].Value.ToString();
                txtXacNhanMK.Text = txtMatKhau.Text;
                bool vaiTro = Convert.ToBoolean(row.Cells[4].Value);
                bool trangThai = Convert.ToBoolean(row.Cells[5].Value);
                rdoQuanLy.Checked = vaiTro;
                rdoNhanVien.Checked = !vaiTro;
                rdoHoatDong.Checked = trangThai;
                rdoNgungHoatDong.Checked = !trangThai;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không tải được dữ liệu: " + ex, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //btn Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            NhanVienDTO nv = LayDuLieuTuForm();
            string xacNhan = txtXacNhanMK.Text.Trim();
            string result = NVBLL.ThemNhanVien(nv, xacNhan);

            if(result == "OK")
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
            NhanVienDTO nv = LayDuLieuTuForm();
            string xacNhan = txtXacNhanMK.Text.Trim();
            string result = NVBLL.UpdateNhanVien(nv, xacNhan);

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
            NhanVienDTO nv = LayDuLieuTuForm();
            string result = NVBLL.DeleteNhanVien(nv);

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

        //Tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            try
            {
                dgvDSNhanVien.DataSource = NVBLL.SeachNhanVien(tuKhoa);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //btn làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa trắng các ô nhập
            txtHoVaTen.Clear();
            txtEmail.Clear();
            txtMatKhau.Clear();
            txtXacNhanMK.Clear();
            txtTimKiem.Clear();

            // Reset về radio mặc định
            rdoQuanLy.Checked = false;
            rdoNhanVien.Checked = false;
            rdoHoatDong.Checked = false;
            rdoNgungHoatDong.Checked = false ;

            // Bỏ chọn dòng trong DataGridView nếu có
            dgvDSNhanVien.ClearSelection();

            //Load lại dataGridView
            NapDuLieu();
        }
    }
}
