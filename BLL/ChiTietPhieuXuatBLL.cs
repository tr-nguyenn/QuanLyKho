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
    public class ChiTietPhieuXuatBLL
    {
        //Khởi tạo đối tượng lớp ChiTietPhieuXuatDAL để xử lý các thao tác truy xuất dữ liệu thẻ lưu động từ cơ sở dữ liệu
        ChiTietPhieuXuatDAL CTPXDAL = new ChiTietPhieuXuatDAL();

        //Check input
        public string KiemTraInput(ChiTietPhieuXuatDTO ctx)
        {
            if (string.IsNullOrWhiteSpace(ctx.MaSanPham))
                return "Vui lòng chọn sản phẩm!";

            if (string.IsNullOrWhiteSpace(ctx.Size))
                return "Vui lòng chọn size!";

            if (!int.TryParse(ctx.SoLuongText, out int soLuong))
                return "Số lượng tồn phải là một số hợp lệ!";
            if (soLuong < 0)
                return "Số lượng nhập không được nhỏ hơn 0!";
            ctx.SoLuong = soLuong;

            return "OK";
        }

        //Lấy All khách hàng
        public DataTable GetALLChiTietPhieuXuat(string maPhieu)
        {
            return CTPXDAL.GetAll(maPhieu);
        }

        //Lấy Size theo sản phẩm
        public DataTable GetSizeTheoSanPham(string maSanPham)
        {
            return CTPXDAL.GetSizeTheoSanPham(maSanPham);
        }

        //Thêm chi tiết phiếu nhập hàng
        public string ThemChiPhieuXuat(ChiTietPhieuXuatDTO ctx)
        {
            string kq = KiemTraInput(ctx);
            if (kq != "OK") return kq;
            try
            {
                return CTPXDAL.Insert(ctx) ? "OK" : "Thêm thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Sửa chi tiết phiếu nhập hàng
        public string SuaChiTietPhieuXuat(ChiTietPhieuXuatDTO ctx)
        {
            string kq = KiemTraInput(ctx);
            if (kq != "OK") return kq;
            try
            {
                return CTPXDAL.Update(ctx) ? "OK" : "Sửa thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Xoá khách hàng
        public string DeleteChiTietPhieuXuat(ChiTietPhieuXuatDTO ctx)
        {
            try
            {
                return CTPXDAL.Delete(ctx) ? "OK" : "Xoá khách hàng thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Tìm kiếm khách hàng
        public DataTable SeachChiTietPhieuXuat(string tuKhoa)
        {
            return CTPXDAL.Search(tuKhoa);
        }
    }
}
