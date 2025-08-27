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
    public class PhieuNhapHangBLL
    {
        // Tạo đối tượng lớp PhieuNhapHangDAL
        PhieuNhapHangDAL PNHDAL = new PhieuNhapHangDAL();

        //Lấy All loại sản phẩm
        public DataTable GetAllPhieuNhap()
        {
            return PNHDAL.GetALL();
        }

        //Lấy All nhân viên
        public DataTable GetALLPhieuNhap()
        {
            return PNHDAL.GetALL();
        }

        //Thêm nhân viên
        public string ThemPhieuNhap(PhieuNhapHangDTO pn)
        {
            try
            {
                return PNHDAL.Insert(pn) ? "OK" : "Thêm thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Sửa nhân viên
        public string UpdatePhieuNhap(PhieuNhapHangDTO pn)
        {
            try
            {
                return PNHDAL.Update(pn) ? "OK" : "Cập nhật thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Xoá nhân viên
        public string DeletePhieuNhap(PhieuNhapHangDTO pn)
        {
            try
            {
                return PNHDAL.Delete(pn) ? "OK" : "Xoá nhân viên thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Tìm kiếm nhân viên
        public DataTable SeachPhieuNhap(string tuKhoa)
        {
            return PNHDAL.Search(tuKhoa);
        }
    }
}
