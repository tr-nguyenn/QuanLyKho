using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class NhanVienDTO
    {
        //Tạo đối tượng để nhận dữ liệu từ form (Người dùng nhập vào)
        public string MaNhanVien { get; set; }
        public string HoTen {  get; set; }
        public string Email {  get; set; }
        public string MatKhau {  get; set; }
        public bool VaiTro {  get; set; }
        public bool TrangThai {  get; set; }
    }
}
