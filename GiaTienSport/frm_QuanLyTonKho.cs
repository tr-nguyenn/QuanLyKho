using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using BLL;
using DTO;
using Sunny.UI.Win32;
using static System.Windows.Forms.LinkLabel;
using Helpers;

namespace GiaTienSport
{
    public partial class frm_QuanLyTonKho : Form
    {
        //Khởi tạo đối tượng lớp TonKhoBLL
        TonKhoBLL TKBLL = new TonKhoBLL();
        public frm_QuanLyTonKho()
        {
            InitializeComponent();
        }

        //Hàm lấy dữ liệu từ form để tái sử dụng
        private TonKhoDTO LayDuLieuTuForm()
        {
            TonKhoDTO tk = new TonKhoDTO();
            tk.MaSanPham = cboSanPham.SelectedValue?.ToString();
            tk.Size = txtSize.Text;
            tk.SoLuongTonText = txtSoLuongTon.Text;
            return tk;
        }

       

        // --- Hàm nạp dữ liệu ---
        private void NapDuLieu()
        {
            try
            {
                dgv_TonKho.DataSource = TKBLL.GetALLTonKho();
                DataGridViewHelper.DinhDangGridTonKho(dgv_TonKho); // Dùng hàm định dạng lưới từ DataGridViewHelper
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //Load cboLoaiSanPham
        private void LoadCboLoaiSanPham()
        {
            LoaiSanPhamBLL loaiTKBLL = new LoaiSanPhamBLL();
            DataTable dt = loaiTKBLL.GetALLLoaiSanPham();

            cboLoaiSanPham.DataSource = dt;
            cboLoaiSanPham.DisplayMember = "TenLoai"; // Hiển thị tên loại
            cboLoaiSanPham.ValueMember = "MaLoai";    // Giá trị thực tế là mã
            cboLoaiSanPham.SelectedIndex = -1; // Không chọn gì lúc đầu
        }


        //Load cboSanPham ko chọn loại sản phẩm
        private void LoadCboSanPham()
        {
            SanPhamBLL TKBLL = new SanPhamBLL();
            DataTable dt = TKBLL.GetALLSanPham();
            cboSanPham.DataSource = dt;
            cboSanPham.DisplayMember = "TenSanPham"; // Hiển thị tên loại
            cboSanPham.ValueMember = "MaSanPham";    // Giá trị thực tế là mã
            cboSanPham.SelectedIndex = -1; // Không chọn gì lúc đầu
        }

        //Load sản phẩm khi chọn loại sản phẩm
        private void cboLoaiSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLoaiSanPham.SelectedIndex != -1)
            {
                SanPhamBLL TKBLL = new SanPhamBLL();
                string maLoai = cboLoaiSanPham.SelectedValue.ToString();
                DataTable dt = TKBLL.GetSanPhamTheoLoai(maLoai);
                cboSanPham.DataSource = dt;
                cboSanPham.DisplayMember = "TenSanPham";
                cboSanPham.ValueMember = "MaSanPham";
                cboSanPham.SelectedIndex = -1;
            }
        }

        //Load dữ liệu lên dataGridView
        private void frm_QuanLyTonKho_Load(object sender, EventArgs e)
        {
            NapDuLieu();
            LoadCboLoaiSanPham();
            LoadCboSanPham();
        }

        //Click dữ liệu đổ lên form
        private void dgv_TonKho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                dgv_TonKho.Rows[e.RowIndex].Selected = true;

                DataGridViewRow row = dgv_TonKho.SelectedRows[0];
                cboLoaiSanPham.SelectedValue = row.Cells[0].Value.ToString();
                cboSanPham.SelectedValue = row.Cells[2].Value.ToString();
                txtSize.Text = row.Cells[4].Value.ToString();
                txtSoLuongTon.Text = row.Cells[5].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không tải được dữ liệu: " + ex, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //btn thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            TonKhoDTO tk = LayDuLieuTuForm();
            string result = TKBLL.ThemTonKho(tk);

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

        //btn sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            TonKhoDTO tk = LayDuLieuTuForm();
            string result = TKBLL.UpdateTonKho(tk);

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

        //btn xoá
        private void btnXoa_Click(object sender, EventArgs e)
        {
            TonKhoDTO tk = LayDuLieuTuForm();
            string result = TKBLL.DeleteTonKho(tk);

            if (result == "OK")
            {
                MessageBox.Show("Xoá sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NapDuLieu();
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show(tk.Size);
            }
        }

        //btn làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa trắng các ô nhập
            txtSoLuongTon.Clear();
            txtSize.Clear();
            txtTimKiem.Clear();
            cboLoaiSanPham.SelectedIndex = -1;
            cboSanPham.SelectedIndex = -1;
            // Bỏ chọn dòng trong DataGridView nếu có
            dgv_TonKho.ClearSelection();

            //Load lại dataGridView
            NapDuLieu();
        }

        //btn tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            try
            {
                dgv_TonKho.DataSource = TKBLL.SeachTonKho(tuKhoa);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
