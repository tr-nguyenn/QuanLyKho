using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ThongKeBLL
    {
        private ThongKeDAL thongKeDAL = new ThongKeDAL();

        public DataTable LayThongKeChiTietTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            return thongKeDAL.LayThongKeChiTiet(tuNgay, denNgay);
        }

        public DataTable LaySanPhamBanChay(DateTime tuNgay, DateTime denNgay)
        {
            return thongKeDAL.ThongKeSanPhamBanChay(tuNgay, denNgay);
        }

        public DataTable SanPhamTonKhoThap()
        {
            return thongKeDAL.sp_ThongKeTonKhoThap();
        }
    }
}
