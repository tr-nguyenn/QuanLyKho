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
    public partial class frm_QuanLySanPham : Form
    {
        // Khởi tạo đối tượng lớp SanPhamBLL
        private SanPhamBLL SPBLL = new SanPhamBLL();
        public frm_QuanLySanPham()
        {
            InitializeComponent();
        }

        //Hàm lấy dữ liệu từ form để tái sử dụng
        private SanPhamDTO LayDuLieuTuForm()
        {
            SanPhamDTO sp = new SanPhamDTO();
            sp.TenSanPham = txtTenSanPham.Text;
            sp.GiaNhapText = txtDonGiaNhap.Text;
            sp.GiaXuatText = txtDonGiaXuat.Text;
            sp.MaLoai = cboLoaiSanPham.SelectedValue?.ToString();
            sp.TrangThai = rdoConBan.Checked;

            if (dgv_SanPham.SelectedRows.Count > 0)
            {
                sp.MaSanPham = dgv_SanPham.SelectedRows[0].Cells["MaSanPham"].Value.ToString();
            }

            return sp;
        }

       

        // --- Hàm nạp dữ liệu ---
        private void NapDuLieu()
        {
            try
            {
                dgv_SanPham.DataSource = SPBLL.GetALLSanPham();
                DataGridViewHelper.DinhDangGridSanPham(dgv_SanPham);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Load cboLoaiSanPham
        private void LoadCboLoaiSanPham()
        {
            LoaiSanPhamBLL loaiSPBLL = new LoaiSanPhamBLL();
            DataTable dt = loaiSPBLL.GetALLLoaiSanPham();

            cboLoaiSanPham.DataSource = dt;
            cboLoaiSanPham.DisplayMember = "TenLoai"; // Hiển thị tên loại
            cboLoaiSanPham.ValueMember = "MaLoai";    // Giá trị thực tế là mã
            cboLoaiSanPham.SelectedIndex = -1; // Không chọn gì lúc đầu
        }

        //Load dữ liệu lên dataGridView
        private void frm_QuanLySanPham_Load(object sender, EventArgs e)
        {
            NapDuLieu();
            LoadCboLoaiSanPham();
            rdoConBan.Checked = true;
        }

        //Click dữ liệu đổ lên form
        private void dgv_SanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                dgv_SanPham.Rows[e.RowIndex].Selected = true;
                DataGridViewRow row = dgv_SanPham.SelectedRows[0];
                txtTenSanPham.Text = row.Cells[1].Value.ToString();
                txtDonGiaNhap.Text = row.Cells[2].Value.ToString();
                txtDonGiaXuat.Text = row.Cells[3].Value.ToString();
                cboLoaiSanPham.SelectedValue = row.Cells[4].Value.ToString();
                bool trangThai = Convert.ToBoolean(row.Cells[5].Value);
                rdoConBan.Checked = trangThai;
                rdoNgungBan.Checked = !trangThai;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không tải được dữ liệu: " + ex, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //btn Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            SanPhamDTO sp = LayDuLieuTuForm();
            string result = SPBLL.ThemSanPham(sp);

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

        //btn Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            SanPhamDTO sp = LayDuLieuTuForm();
            string result = SPBLL.UpdateSanPham(sp);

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

        //btn Xoá
        private void btnXoa_Click(object sender, EventArgs e)
        {
            SanPhamDTO sp = LayDuLieuTuForm();
            string result = SPBLL.DeleteSanPham(sp);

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

        //btn Làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa trắng các ô nhập
            txtTenSanPham.Clear();
            txtDonGiaNhap.Clear();
            txtDonGiaXuat.Clear();
            cboLoaiSanPham.SelectedIndex = -1;
            rdoConBan.Checked = false;
            rdoNgungBan.Checked = false;
            txtTimKiem.Clear();

            // Bỏ chọn dòng trong DataGridView nếu có
            dgv_SanPham.ClearSelection();

            //Load lại dataGridView
            NapDuLieu();
        }

        //btn Tìm kiếm
        private void bntTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            try
            {
                dgv_SanPham.DataSource = SPBLL.SeachSanPham(tuKhoa);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
