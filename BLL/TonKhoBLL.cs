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
    public class TonKhoBLL
    {
        //Khởi tạo đối tượng lớp TonKhoDAL
        TonKhoDAL TKDAL = new TonKhoDAL();

        //Hàm kiểm tra dữ liệu đầu vào
        public string KiemTraInput(TonKhoDTO tk)
        {
            if (string.IsNullOrWhiteSpace(tk.MaSanPham))
                return "Vui lòng chọn sản phẩm!";

            if (!int.TryParse(tk.SoLuongTonText, out int soLuongTon))
                return "Số lượng tồn phải là một số hợp lệ!";
            if (soLuongTon < 0)
                return "Số lượng tồn không được nhỏ hơn 0!";
            tk.SoLuongTon = soLuongTon;

            return "OK";
        }

        //Lấy All tồn kho
        public DataTable GetALLTonKho()
        {
            return TKDAL.GetAll();
        }

        //Thêm loại tồn kho
        public string ThemTonKho(TonKhoDTO tk)
        {
            string kq = KiemTraInput(tk);
            if (kq != "OK") return kq;

            try
            {
                return TKDAL.Insert(tk) ? "OK" : "Thêm thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Sửa loại tồn kho
        public string UpdateTonKho(TonKhoDTO tk)
        {
            string kq = KiemTraInput(tk);
            if (kq != "OK") return kq;

            try
            {
                return TKDAL.Update(tk) ? "OK" : "Cập nhật thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Xoá loại tồn kho
        public string DeleteTonKho(TonKhoDTO tk)
        {
            try
            {
                return TKDAL.Delete(tk) ? "OK" : "Xoá tồn kho thất bại!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //Tìm kiếm loại tồn kho
        public DataTable SeachTonKho(string tuKhoa)
        {
            return TKDAL.Search(tuKhoa);
        }
    }
}
