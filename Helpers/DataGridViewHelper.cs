using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace Helpers
{
    public static class DataGridViewHelper
    {
        // Hàm hỗ trợ nội bộ để đỡ lặp lại
        private static void SetHeader(DataGridView dgv, string columnName, string headerText, float fillWeight, DataGridViewContentAlignment? alignment = null)
        {
            if (dgv.Columns.Contains(columnName))
            {
                var col = dgv.Columns[columnName];
                col.HeaderText = headerText;
                col.FillWeight = fillWeight;
                if (alignment != null)
                    col.DefaultCellStyle.Alignment = alignment.Value;
            }
        }

        //Nhân viên
        public static void DinhDangGridNhanVien(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Tiêu đề căn giữa + in đậm + font 9
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            // set các cột
            SetHeader(dgv, "MaNhanVien", "Mã nhân viên", 80);
            SetHeader(dgv, "HoTen", "Họ tên", 150);
            SetHeader(dgv, "Email", "Email", 200, DataGridViewContentAlignment.MiddleLeft);
            SetHeader(dgv, "MatKhau", "Mật Khẩu", 100);
            SetHeader(dgv, "VaiTro", "Vai Trò", 70);
            SetHeader(dgv, "TrangThai", "Trạng Thái", 70);
        }

        // Khách hàng
        public static void DinhDangGridKhachHang(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            SetHeader(dgv, "MaKhachHang", "Mã khách hàng", 80);
            SetHeader(dgv, "TenKhachHang", "Tên khách hàng", 150);
            SetHeader(dgv, "SoDienThoai", "Số điện thoại", 100, DataGridViewContentAlignment.MiddleCenter);
            SetHeader(dgv, "DiaChi", "Địa chỉ", 200, DataGridViewContentAlignment.MiddleLeft);
        }

        // Loại sản phẩm
        public static void DinhDangGridLoaiSanPham(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            SetHeader(dgv, "MaLoai", "Mã loại", 80);
            SetHeader(dgv, "TenLoai", "Tên loại sản phẩm", 150);
            SetHeader(dgv, "GhiChu", "Ghi chú", 200, DataGridViewContentAlignment.MiddleLeft);
        }

        //Sản phẩm 
        public static void DinhDangGridSanPham(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            SetHeader(dgv, "MaSanPham", "Mã sản phẩm", 80);
            SetHeader(dgv, "TenSanPham", "Tên sản phẩm", 150);
            SetHeader(dgv, "GiaNhap", "Giá nhập", 100, DataGridViewContentAlignment.MiddleRight);
            SetHeader(dgv, "GiaXuat", "Giá xuất", 100, DataGridViewContentAlignment.MiddleRight);
            SetHeader(dgv, "TrangThai", "Trạng thái", 80, DataGridViewContentAlignment.MiddleCenter);
        }

        // Phiếu nhập hàng
        public static void DinhDangGridPhieuNhap(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            SetHeader(dgv, "MaPhieu", "Mã phiếu", 80);
            SetHeader(dgv, "MaNhanVien", "Mã nhân viên", 100);
            SetHeader(dgv, "HoTen", "Người tạo phiếu", 150);
            SetHeader(dgv, "NgayTao", "Ngày tạo", 100, DataGridViewContentAlignment.MiddleCenter);
            SetHeader(dgv, "GhiChu", "Ghi chú", 200, DataGridViewContentAlignment.MiddleLeft);
        }

        // Chi tiết phiếu nhập
        public static void DinhDangGridChiTietPhieuNhap(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            SetHeader(dgv, "ID", "ID", 50, DataGridViewContentAlignment.MiddleCenter);
            SetHeader(dgv, "MaPhieu", "Mã phiếu", 90);
            SetHeader(dgv, "MaSanPham", "Mã sản phẩm", 120);
            SetHeader(dgv, "Size", "Size", 70, DataGridViewContentAlignment.MiddleCenter);
            SetHeader(dgv, "SoLuong", "Số lượng nhập", 100, DataGridViewContentAlignment.MiddleRight);
            SetHeader(dgv, "GiaNhap", "Giá nhập", 100, DataGridViewContentAlignment.MiddleRight);
            SetHeader(dgv, "ThanhTien", "Thành tiền", 120, DataGridViewContentAlignment.MiddleRight);
        }

        //Phiếu xuất hàng
        public static void DinhDangGridPhieuXuatHang(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            SetHeader(dgv, "MaPhieu", "Mã phiếu", 80);
            SetHeader(dgv, "NgayTao", "Ngày tạo", 100, DataGridViewContentAlignment.MiddleCenter);
            SetHeader(dgv, "NguoiTaoPhieu", "Người tạo phiếu", 130);
            SetHeader(dgv, "TenKhachHang", "Tên khách hàng", 150);
            SetHeader(dgv, "SoDienThoai", "Số điện thoại", 100, DataGridViewContentAlignment.MiddleCenter);
            SetHeader(dgv, "DiaChi", "Địa chỉ", 200, DataGridViewContentAlignment.MiddleLeft);
            SetHeader(dgv, "GhiChu", "Ghi chú", 150, DataGridViewContentAlignment.MiddleLeft);

            // Ẩn cột MaKhachHang nếu tồn tại
            if (dgv.Columns.Contains("MaKhachHang"))
                dgv.Columns["MaKhachHang"].Visible = false;
            //Ẩn cột MaNhanVien nếu tồn tại
            if (dgv.Columns.Contains("MaNhanVien"))
                dgv.Columns["MaNhanVien"].Visible = false;
        }

        //Chi tiết phiếu xuất hàng
        public static void DinhDangGridChiTietPhieuXuat(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            SetHeader(dgv, "ID", "ID", 50, DataGridViewContentAlignment.MiddleCenter);
            SetHeader(dgv, "MaPhieu", "Mã phiếu", 90);
            SetHeader(dgv, "MaSanPham", "Mã sản phẩm", 90);
            SetHeader(dgv, "TenSanPham", "Tên sản phẩm", 120);
            SetHeader(dgv, "Size", "Size", 70, DataGridViewContentAlignment.MiddleCenter);
            SetHeader(dgv, "SoLuong", "Số lượng nhập", 100, DataGridViewContentAlignment.MiddleRight);
            SetHeader(dgv, "GiaXuat", "Đơn giá", 100, DataGridViewContentAlignment.MiddleRight);
            SetHeader(dgv, "ThanhTien", "Thành tiền", 120, DataGridViewContentAlignment.MiddleRight);
        }

        //Tồn kho
        public static void DinhDangGridTonKho(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            SetHeader(dgv, "MaLoai", "Mã loại", 80);
            SetHeader(dgv, "TenLoai", "Tên loại", 120);
            SetHeader(dgv, "MaSanPham", "Mã sản phẩm", 100);
            SetHeader(dgv, "TenSanPham", "Tên sản phẩm", 150);
            SetHeader(dgv, "Size", "Size", 70, DataGridViewContentAlignment.MiddleCenter);
            SetHeader(dgv, "SoLuongTon", "Số lượng tồn", 100, DataGridViewContentAlignment.MiddleRight);
        }

        //Thống kê số lượng nhập, xuất theo ngày
        public static void DinhDangGridThongKeNhapXuat(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            SetHeader(dgv, "MaSanPham", "Mã sản phẩm", 80);
            SetHeader(dgv, "TenSanPham", "Tên sản phẩm", 80);
            SetHeader(dgv, "Ngay", "Ngày", 100);
            SetHeader(dgv, "SoLuongNhap", "Số lượng nhập", 120);
            SetHeader(dgv, "SoLuongXuat", "Số lượng xuất", 120);
        }

        //Thống kê sản phẩm bán chạy
        public static void DinhDangDRVSanPhamBanChay(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            SetHeader(dgv, "MaSanPham", "Mã sản phẩm", 80);
            SetHeader(dgv, "TenSanPham", "Tên sản phẩm", 80);
            SetHeader(dgv, "TongSoLuongBan", "Tổng số lượng bán", 150);
        }

        // Thống kê sản phẩm tồn kho thấp
        public static void DinhDangDGVTonKhoThap(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            SetHeader(dgv, "MaSanPham", "Mã sản phẩm", 80);
            SetHeader(dgv, "TenSanPham", "Tên sản phẩm", 80);
            SetHeader(dgv, "Size", "Size", 150);
            SetHeader(dgv, "SoLuongTon", "Số lượng tồn", 150);
        }
    }
}
