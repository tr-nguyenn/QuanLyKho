using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BLL
{
    public class TaiKhoanBLL
    {
        // Khởi tạo lớp xử lý dữ liệu tài khoản (Data Access Layer)
        TaiKhoanDAL tkDAL = new TaiKhoanDAL();

        //Kiểm tra dữ liệu người dùng nhập
        public string KiemTraDangNhap(string email, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(email))
                return "Vui lòng nhập emai!l";

            if (!email.Contains("@") || !email.Contains("."))
                return "Email không đúng định dạng!";

            if (string.IsNullOrWhiteSpace(matKhau))
                return "Vui lòng nhập mật khẩu!";

            if (matKhau.Length < 6)
                return "Mật khẩu phải từ 6 ký tự trở lên!";

            return "OK";
        }

        public string DangNhap(string email, string matKhau, out TaiKhoanDTO nv)
        {
            nv = null;
            
            string check = KiemTraDangNhap(email, matKhau);
            if(check != "OK") return check;

            nv = tkDAL.DangNhap(email.Trim(), matKhau.Trim());

            if (nv == null)
                return "Email hoặc mật khẩu không đúng!";

            if (!nv.TrangThai)
                return "Tài khoản bị khóa!";

            return "OK";
        }


        // II. Đổi mật khẩu
        //Hàm check input email
        public string KiemTraEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return "Vui lòng nhập email!";
            if (!email.Contains("@") || !email.Contains("."))
                return "Email không đúng định dạng!";
            return "OK";
        }

        //Hàm check input mật khẩu mới
        public string KiemTraMatKhauMoi(string matKhauMoi, string xacNhanMatKhau)
        {
            if (string.IsNullOrWhiteSpace(matKhauMoi))
                return "Vui lòng nhập mật khẩu mới!";
            if (matKhauMoi.Length < 6)
                return "Mật khẩu mới phải từ 6 ký tự trở lên!";
            if(matKhauMoi != xacNhanMatKhau)
                return "Nhập lại nhật khẩu không khớp!";
            return "OK";
        }

        //Check mail và gọi DAL
        public string GuiXacThucEmail(string email)
        {
            string check = KiemTraEmail(email);
            if (check != "OK") return check;
            if (!tkDAL.CheckEmailTontai(email.Trim()))
                return "Email không tồn tại trong hệ thống!";
            return "OK";
        }

        // Check mật khẩu mới và gọi DAL
        public string DoiMatKhau(string matKhauMoi, string xacNhanMatKhau, string email)
        {
            string check = KiemTraMatKhauMoi(matKhauMoi, xacNhanMatKhau);
            if (check != "OK") return check;
            if (!tkDAL.DoiMatKhau(email, matKhauMoi))
                return "Đổi mật khẩu không thành công!";
            return "OK";
        }
    }
}
