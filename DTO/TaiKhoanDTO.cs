using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class TaiKhoanDTO
    {
        public string Email { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }
        public bool VaiTro { get; set; }      // true = quản lý, false = nhân viên
        public bool TrangThai { get; set; }   // true = hoạt động
        public string MaNhanVien { get; set; } // Mã nhân viên, có thể dùng để phân quyền hoặc xác định người dùng
    }
}
