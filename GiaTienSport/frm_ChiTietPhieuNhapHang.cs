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
    public partial class frm_ChiTietPhieuNhapHang : Form
    {
        ChiTietPhieuNhapBLL CTPNBLL = new ChiTietPhieuNhapBLL();
        private string _maPhieu;
        public frm_ChiTietPhieuNhapHang(string maPhieu)
        {
            InitializeComponent();
            _maPhieu = maPhieu;
        }


        //Hàm lấy dữ liệu từ form để tái sử dụng
        private ChiTietPhieuNhapDTO LayDuLieuTuForm()
        {
            ChiTietPhieuNhapDTO ctp = new ChiTietPhieuNhapDTO();
            ctp.MaPhieu = _maPhieu;
            ctp.MaSanPham = cboSanPham.SelectedValue?.ToString();
            ctp.Size = cboSize.SelectedValue?.ToString();
            ctp.SoLuongText = txtSoLuongNhap.Text;
            if (dgv_ChiTietPhieuNhap.SelectedRows.Count > 0)
            {
                ctp.ID = Convert.ToInt32(dgv_ChiTietPhieuNhap.SelectedRows[0].Cells["ID"].Value);
            }
            return ctp;
        }

        // --- Hàm nạp dữ liệu ---
        private void NapDuLieu()
        {
            try
            {
                dgv_ChiTietPhieuNhap.DataSource = CTPNBLL.GetALLChiTietPhieuNhap(_maPhieu);
                DataGridViewHelper.DinhDangGridChiTietPhieuNhap(dgv_ChiTietPhieuNhap);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Click lấy dữ liệu
        private void dgv_ChiTietPhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                dgv_ChiTietPhieuNhap.Rows[e.RowIndex].Selected = true;
                DataGridViewRow row = dgv_ChiTietPhieuNhap.SelectedRows[0];
                string maSP = row.Cells["MaSanPham"].Value.ToString();
                string size = row.Cells["Size"].Value.ToString();
                cboSanPham.SelectedValue = maSP;
                LoadCboSize(maSP);
                cboSize.SelectedValue = size;
                txtSoLuongNhap.Text = row.Cells["SoLuong"].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không tải được dữ liệu: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //Load cboLoaiSanPham
        private void LoadCboLoaiSanPham()
        {
            LoaiSanPhamBLL loaiTKBLL = new LoaiSanPhamBLL();
            DataTable dt = loaiTKBLL.GetALLLoaiSanPham();
            cboLoaiSanPham.DataSource = dt;
            cboLoaiSanPham.DisplayMember = "TenLoai";
            cboLoaiSanPham.ValueMember = "MaLoai";
            cboLoaiSanPham.SelectedIndex = -1;
        }

        //Load cboSanPham ko chọn loại sản phẩm
        private void LoadCboSanPham()
        {
            SanPhamBLL TKBLL = new SanPhamBLL();
            DataTable dt = TKBLL.GetALLSanPham();

            cboSanPham.DataSource = dt;
            cboSanPham.DisplayMember = "TenSanPham";
            cboSanPham.ValueMember = "MaSanPham";
            cboSanPham.SelectedIndex = -1;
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

        //Hàm Load Size
        private void LoadCboSize(string maSanPham)
        {
            DataTable dt = CTPNBLL.GetSizeTheoSanPham(maSanPham);
            cboSize.DataSource = dt;
            cboSize.DisplayMember = "Size";
            cboSize.ValueMember = "Size";
            cboSize.SelectedIndex = -1;
        }

        //cboSanPham_SelectedIndexChanged (load size của sản phẩm lên combox)
        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedIndex != -1)
            {
                string maSanPham = cboSanPham.SelectedValue.ToString();
                LoadCboSize(maSanPham);
            }
        }

        // Load dữ liệu
        private void frm_ChiTietPhieuNhapHang_Load(object sender, EventArgs e)
        {
            LoadCboLoaiSanPham();
            LoadCboSanPham();
            NapDuLieu();
        }

        //btn thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            ChiTietPhieuNhapDTO ctp = LayDuLieuTuForm();
            string result = CTPNBLL.ThemChiPhieuNhap(ctp);

            if (result == "OK")
            {
                MessageBox.Show("Thêm chi tiết phiếu nhập hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            ChiTietPhieuNhapDTO ctp = LayDuLieuTuForm();
            string result = CTPNBLL.SuaChiPhieuNhap(ctp);

            if (result == "OK")
            {
                MessageBox.Show("Sửa chi tiết phiếu nhập hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NapDuLieu();
            }
            else
            {
                MessageBox.Show(result, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // btn Xoá
        private void btnXoa_Click(object sender, EventArgs e)
        {
            ChiTietPhieuNhapDTO ctp = LayDuLieuTuForm();
            string result = CTPNBLL.DeleteChiTietPhieuNhap(ctp);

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
            txtSoLuongNhap.Clear();
            txtTimKiem.Clear();
            cboLoaiSanPham.SelectedIndex = -1;
            cboSanPham.SelectedIndex = -1;
            cboSize.SelectedIndex = -1;


            // Bỏ chọn dòng trong DataGridView nếu có
            dgv_ChiTietPhieuNhap.ClearSelection();

            //Load lại dataGridView
            NapDuLieu();
        }

        //btn tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            try
            {
                dgv_ChiTietPhieuNhap.DataSource = CTPNBLL.SeachChiTietPhieuNhap(tuKhoa);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
