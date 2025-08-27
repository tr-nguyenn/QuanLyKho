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
    public class LoaiSanPhamBLL
    {
        //Khởi tạo đối tượng lớp LoaiSanPhamDAL để xử lý các thao tác truy xuất dữ liệu thẻ lưu động từ cơ sở dữ liệu
        LoaiSanPhamDAL LSPDAL = new LoaiSanPhamDAL();

        //Hàm kiểm tra dữ liệu đầu vào
        public string KiemTraInput(LoaiSanPhamDTO lsp)
        {
            if (string.IsNullOrWhiteSpace(lsp.TenLoai))
                return "Tên loại sản phầm không được bỏ trống!";

            return "OK";
        }

        //Lấy All loại sản phẩm
        public DataTable GetALLLoaiSanPham()
        {
            return LSPDAL.GetAll();
        }

        //Thêm loại sản phẩm
        public string ThemLoaiSanPham(LoaiSanPhamDTO lsp)
        {
            string kq = KiemTraInput(lsp);
            if (kq != "OK") return kq;

            try
            {
                return LSPDAL.Insert(lsp) ? "OK" : "Thêm thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Sửa loại sản phẩm
        public string UpdateLoaiSanPham(LoaiSanPhamDTO lsp)
        {
            string kq = KiemTraInput(lsp);
            if (kq != "OK") return kq;

            try
            {
                return LSPDAL.Update(lsp) ? "OK" : "Cập nhật thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Xoá loại sản phẩm
        public string DeleteLoaiSanPham(LoaiSanPhamDTO lsp)
        {
            try
            {
                return LSPDAL.Delete(lsp) ? "OK" : "Xoá loại sản phẩm thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Tìm kiếm loại sản phẩm
        public DataTable SeachLoaiSanPham(string tuKhoa)
        {
            return LSPDAL.Search(tuKhoa);
        }
    }
}
