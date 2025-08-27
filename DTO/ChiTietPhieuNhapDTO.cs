using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietPhieuNhapDTO
    {
        public int ID { get; set; }
        public string MaPhieu {  get; set; }
        public string MaSanPham {  get; set; }
        public string Size { get; set; } 
        public string SoLuongText { get; set; }
        public int SoLuong { get; set; } 
    }
}
