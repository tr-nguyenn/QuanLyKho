using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BLL
{
    public class SanPhamBLL
    {
        //Khởi tạo đối tượng lớp SanPhamDAL để xử lý các thao tác truy xuất dữ liệu thẻ lưu động từ cơ sở dữ liệu
        SanPhamDAL SPDAL = new SanPhamDAL();

        //Hàm kiểm tra dữ liệu đầu vào
        public string KiemTraInput(SanPhamDTO sp)
        {
            if (string.IsNullOrWhiteSpace(sp.TenSanPham))
                return "Tên sản phẩm không được bỏ trống!";

            if (!decimal.TryParse(sp.GiaNhapText, out decimal giaNhap))
                return "Đơn giá nhập phải là một số hợp lệ!";
            if (giaNhap < 0)
                return "Đơn giá nhập không được nhỏ hơn 0!";
            sp.GiaNhap = giaNhap;

            if (!decimal.TryParse(sp.GiaXuatText, out decimal giaXuat))
                return "Đơn giá xuất phải là một số hợp lệ!";
            if (giaXuat < 0)
                return "Đơn giá xuất không được nhỏ hơn 0!";
            sp.GiaXuat = giaXuat;

            if (string.IsNullOrWhiteSpace(sp.MaLoai))
                return "Mã loại sản phẩm không được bỏ trống!";

            return "OK";
        }

        //Lấy All loại sản phẩm
        public DataTable GetALLSanPham()
        {
            return SPDAL.GetAll();
        }

        //Tạo phương thức lọc sản phẩm theo mã loại
        public DataTable GetSanPhamTheoLoai(string maLoai)
        {
            return SPDAL.GetSanPhamTheoLoai(maLoai);
        }

        //Thêm loại sản phẩm
        public string ThemSanPham(SanPhamDTO sp)
        {
            string kq = KiemTraInput(sp);
            if (kq != "OK") return kq;

            try
            {
                return SPDAL.Insert(sp) ? "OK" : "Thêm thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Sửa loại sản phẩm
        public string UpdateSanPham(SanPhamDTO sp)
        {
            string kq = KiemTraInput(sp);
            if (kq != "OK") return kq;

            try
            {
                return SPDAL.Update(sp) ? "OK" : "Cập nhật thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Xoá loại sản phẩm
        public string DeleteSanPham(SanPhamDTO sp)
        {
            try
            {
                return SPDAL.Delete(sp) ? "OK" : "Xoá loại sản phẩm thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Tìm kiếm loại sản phẩm
        public DataTable SeachSanPham(string tuKhoa)
        {
            return SPDAL.Search(tuKhoa);
        }
    }
}
