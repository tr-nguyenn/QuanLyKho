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
    public partial class frm_QuanLyLoaiSanPham : Form
    {
        // Khởi tạo đối tượng lớp LoaiSanPhamBLL
        private LoaiSanPhamBLL LSPBLL = new LoaiSanPhamBLL();
        public frm_QuanLyLoaiSanPham()
        {
            InitializeComponent();
        }

        //Hàm lấy dữ liệu từ form để tái sử dụng
        private LoaiSanPhamDTO LayDuLieuTuForm()
        {
            LoaiSanPhamDTO lsp = new LoaiSanPhamDTO();
            lsp.TenLoai = txtTenloaiSP.Text;
            lsp.GhiChu = txtGhiChu.Text;
            if (dgv_LoaiSanPham.SelectedRows.Count > 0)
            {
                lsp.MaLoai = dgv_LoaiSanPham.SelectedRows[0].Cells["MaLoai"].Value.ToString();
            }
            return lsp;
        }

        // --- Hàm nạp dữ liệu ---
        private void NapDuLieu()
        {
            try
            {
                dgv_LoaiSanPham.DataSource = LSPBLL.GetALLLoaiSanPham();
                DataGridViewHelper.DinhDangGridLoaiSanPham(dgv_LoaiSanPham);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Load dữ liệu lên dataGridView
        private void frm_QuanLyLoaiSanPham_Load(object sender, EventArgs e)
        {
            NapDuLieu();
        }

        //Click dữ liệu đổ lên 
        private void dgv_LoaiSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                dgv_LoaiSanPham.Rows[e.RowIndex].Selected = true;
                DataGridViewRow row = dgv_LoaiSanPham.SelectedRows[0];
                txtTenloaiSP.Text = row.Cells[1].Value.ToString();
                txtGhiChu.Text = row.Cells[2].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không tải được dữ liệu: " + ex, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //btn Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            LoaiSanPhamDTO lsp = LayDuLieuTuForm();
            string result = LSPBLL.ThemLoaiSanPham(lsp);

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
            LoaiSanPhamDTO lsp = LayDuLieuTuForm();
            string result = LSPBLL.UpdateLoaiSanPham(lsp);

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
            LoaiSanPhamDTO lsp = LayDuLieuTuForm();
            string result = LSPBLL.DeleteLoaiSanPham(lsp);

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

        //btn Làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {

            // Xóa trắng các ô nhập
            txtTenloaiSP.Clear();
            txtGhiChu.Clear();
            txtTimKiem.Clear();

            // Bỏ chọn dòng trong DataGridView nếu có
            dgv_LoaiSanPham.ClearSelection();

            //Load lại dataGridView
            NapDuLieu();
        }

        //btn Tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            try
            {
                dgv_LoaiSanPham.DataSource = LSPBLL.SeachLoaiSanPham(tuKhoa);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
