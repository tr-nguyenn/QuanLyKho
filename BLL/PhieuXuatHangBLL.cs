using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BLL.PhieuXuatHangBLL;

namespace BLL
{
    public class PhieuXuatHangBLL
    {
        // Tạo đối tượng lớp PhieuXuatHangDAL
        PhieuXuatHangDAL PXHDAL = new PhieuXuatHangDAL();

        //Lấy All loại sản phẩm
        public DataTable GetAllPhieuXuat()
        {
            return PXHDAL.GetALL();
        }

        //Lấy All nhân viên
        public DataTable GetALLPhieuXuat()
        {
            return PXHDAL.GetALL();
        }

        //Thêm nhân viên
        public string ThemPhieuXuat(PhieuXuatHangDTO px)
        {
            try
            {
                return PXHDAL.Insert(px) ? "OK" : "Thêm thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Sửa nhân viên
        public string UpdatePhieuXuat(PhieuXuatHangDTO px)
        {
            try
            {
                return PXHDAL.Update(px) ? "OK" : "Cập nhật thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Xoá nhân viên
        public string DeletePhieuXuat(PhieuXuatHangDTO px)
        {
            try
            {
                return PXHDAL.Delete(px) ? "OK" : "Xoá phiếu xuất thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Tìm kiếm nhân viên
        public DataTable SeachPhieuXuat(string tuKhoa)
        {
            return PXHDAL.Search(tuKhoa);
        }

        // Tính doanh thu theo ngày
        public decimal TinhDoanhThuTheoNgay(DateTime ngay)
        {
            return PXHDAL.TinhDoanhThuTheoNgay(ngay);
        }

        // Tính doanh thu theo tháng
        public DataTable GetDoanhThuTheoThang(int nam)
        {
            return PXHDAL.TinhDoanhThuTheoThang(nam);
        }

        public DataTable GetPhieuXuatVaKhachHang(string maPhieu)
        {
            return PXHDAL.GetPhieuXuatVaKhachHang(maPhieu); // dal là biến DAL tương ứng
        }

    }
}
