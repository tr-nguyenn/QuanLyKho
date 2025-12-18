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
    public class ChiTietPhieuNhapBLL
    {
        //Khởi tạo đối tượng lớp ChiTietPhieuNhapDAL để xử lý các thao tác truy xuất dữ liệu thẻ lưu động từ cơ sở dữ liệu
        ChiTietPhieuNhapDAL CTPNDAL = new ChiTietPhieuNhapDAL();


        //Check input
        public string KiemTraInput(ChiTietPhieuNhapDTO ctp)
        {
            if (string.IsNullOrWhiteSpace(ctp.MaSanPham))
                return "Vui lòng chọn sản phẩm!";

            if (string.IsNullOrWhiteSpace(ctp.Size))
                return "Vui lòng chọn size!";

            if (!int.TryParse(ctp.SoLuongText, out int soLuong))
                return "Số lượng tồn phải là một số hợp lệ!";
            if (soLuong < 0)
                return "Số lượng nhập không được nhỏ hơn 0!";
            ctp.SoLuong = soLuong;

            return "OK";
        }

        //Lấy All khách hàng
        public DataTable GetALLChiTietPhieuNhap(string maPhieu)
        {
            return CTPNDAL.GetAll(maPhieu);
        }

        //Lấy Size theo sản phẩm
        public DataTable GetSizeTheoSanPham(string maSanPham)
        {
            return CTPNDAL.GetSizeTheoSanPham(maSanPham);
        }

        //Thêm chi tiết phiếu nhập hàng
        public string ThemChiPhieuNhap(ChiTietPhieuNhapDTO ctp)
        {
            string kq = KiemTraInput(ctp);
            if (kq != "OK") return kq;
            try
            {
                return CTPNDAL.Insert(ctp) ? "OK" : "Thêm thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Sửa chi tiết phiếu nhập hàng
        public string SuaChiPhieuNhap(ChiTietPhieuNhapDTO ctp)
        {
            string kq = KiemTraInput(ctp);
            if (kq != "OK") return kq;
            try
            {
                return CTPNDAL.Update(ctp) ? "OK" : "Sửa thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Xoá khách hàng
        public string DeleteChiTietPhieuNhap(ChiTietPhieuNhapDTO ctp)
        {
            try
            {
                return CTPNDAL.Delete(ctp) ? "OK" : "Xoá khách hàng thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Tìm kiếm khách hàng
        public DataTable SeachChiTietPhieuNhap(string tuKhoa)
        {
            return CTPNDAL.Search(tuKhoa);
        }
    }
}
