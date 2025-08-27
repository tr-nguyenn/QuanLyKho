using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class SanPhamDTO
    {
        public string MaSanPham { get; set; }
        public string TenSanPham { get; set; }

        // Lưu tạm chuỗi nhập liệu từ TextBox
        public string GiaNhapText { get; set; }
        public string GiaXuatText { get; set; }

        // Giá trị thực đã kiểm tra và parse
        public decimal GiaNhap { get; set; }
        public decimal GiaXuat { get; set; }

        public string MaLoai { get; set; }
        public bool TrangThai { get; set; }
    }
}
