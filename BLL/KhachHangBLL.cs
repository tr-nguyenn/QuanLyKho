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
    public class KhachHangBLL
    {
        //Khởi tạo đối tượng lớp KhachHangDAL để xử lý các thao tác truy xuất dữ liệu thẻ lưu động từ cơ sở dữ liệu
        KhachHangDAL khDAL = new KhachHangDAL();

        //Hàm kiểm tra dữ liệu đầu vào
        public string KiemTraInput(KhachHangDTO kh)
        {
            if (string.IsNullOrWhiteSpace(kh.TenKhachHang))
                return "Họ và tên khách hàng không được bỏ trống!";

            if (string.IsNullOrWhiteSpace(kh.SoDienThoai))
                return "Số điện thoại khách hàng không được bỏ trống!";

            if  (kh.SoDienThoai.Length != 10)
                return "Số điện thoại phải 10 số!";
            if (string.IsNullOrWhiteSpace(kh.DiaChi))
            {
                return "Vui lòng nhập địa chỉ của khách hàng!";
            }

            return "OK";
        }

        //Lấy All khách hàng
        public DataTable GetALLKhachHang()
        {
            return khDAL.GetAll();
        }

        //Thêm khách hàng
        public string ThemKhachHang(KhachHangDTO kh)
        {
            string kq = KiemTraInput(kh);
            if (kq != "OK") return kq;

            try
            {
                return khDAL.Insert(kh) ? "OK" : "Thêm thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Sửa khách hàng
        public string UpdateKhachHang(KhachHangDTO kh)
        {
            string kq = KiemTraInput(kh);
            if (kq != "OK") return kq;

            try
            {
                return khDAL.Update(kh) ? "OK" : "Cập nhật thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Xoá khách hàng
        public string DeleteKhachHang(KhachHangDTO kh)
        {
            try
            {
                return khDAL.Delete(kh) ? "OK" : "Xoá khách hàng thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Tìm kiếm khách hàng
        public DataTable SeachKhachHang(string tuKhoa)
        {
            return khDAL.Search(tuKhoa);
        }
    }
}
