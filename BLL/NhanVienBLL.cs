    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using DAL;
    using DTO;
    using Sunny.UI;

    namespace BLL
    {
        public class NhanVienBLL
        {
            //Khởi tạo đối tượng lớp NhanVienDAL để xử lý các thao tác truy xuất dữ liệu thẻ lưu động từ cơ sở dữ liệu
            NhanVienDAL nvDAL = new NhanVienDAL();

            //Hàm kiểm tra dữ liệu đầu vào
            public string KiemTraInput(NhanVienDTO nv, string xacNhanMatKhau)
            {
                if (string.IsNullOrWhiteSpace(nv.HoTen))
                    return "Họ và tên không được bỏ trống!";

                if (string.IsNullOrWhiteSpace(nv.Email) || !nv.Email.Contains("@"))
                    return "Email không hợp lệ!";

                if (string.IsNullOrWhiteSpace(nv.MatKhau) || nv.MatKhau.Length < 6)
                    return "Mật khẩu phải có ít nhất 6 kí tự!";
                if (nv.MatKhau != xacNhanMatKhau)
                    return "Xác nhận mật khẩu không trùng khớp!";

                return "OK";
            }

            //Lấy All nhân viên
            public DataTable GetALLNhanVien()
            {
                return nvDAL.GetAll();
            }

            //Thêm nhân viên
            public string ThemNhanVien(NhanVienDTO nv, string xacNhanMatKhau)
            {
                string kq = KiemTraInput(nv, xacNhanMatKhau);
                if(kq != "OK") return kq;

                try
                {
                    return nvDAL.Insert(nv) ? "OK" : "Thêm thất bại!";
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }

            //Sửa nhân viên
            public string UpdateNhanVien(NhanVienDTO nv, string xacNhanMatKhau)
            {
                string kq = KiemTraInput(nv, xacNhanMatKhau);
                if (kq != "OK") return kq;

                try
                {
                    return nvDAL.Update(nv) ? "OK" : "Cập nhật thất bại!";
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }

            //Xoá nhân viên
            public string DeleteNhanVien(NhanVienDTO nv)
            {
                try
                {
                    return nvDAL.Delete(nv) ? "OK" : "Xoá nhân viên thất bại!";
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }

            //Tìm kiếm nhân viên
            public DataTable SeachNhanVien(string tuKhoa)
            {
               return nvDAL.Search(tuKhoa);
            }
        }
    }
