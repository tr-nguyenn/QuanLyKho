using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class PhieuNhapHangDAL
    {
        //Hàm lấy tất cả dữ liệu phiếu nhập hàng
        public DataTable GetALL() 
        {
            try
            {
                using(SqlConnection conn = SqlConnectionData.Connect())
                {
                    SqlCommand cmd = new SqlCommand("sp_GetAllPhieuNhap", conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch(Exception ex)
            {
                throw new Exception("Lỗi khi lấy dữ liệu phiếu nhập hàng: " + ex.Message);
            }
        }

        //Hàm thêm  phiếu nhập hàng
        public bool Insert(PhieuNhapHangDTO pn)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_ThemPhieuNhapHang", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaNhanVien", pn.MaNhanVien);
                    cmd.Parameters.AddWithValue("@NgayTao", pn.NgayTao);
                    cmd.Parameters.AddWithValue("@GhiChu", pn.GhiChu);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi thêm phiếu nhập hàng: " + ex.Message);
            }
        }

        //Sửa  phiếu nhập hàng
        public bool Update(PhieuNhapHangDTO pn)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_SuaPhieuNhapHang", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaPhieu", pn.MaPhieu);
                    cmd.Parameters.AddWithValue("@NgayTao", pn.NgayTao);
                    cmd.Parameters.AddWithValue("@GhiChu", pn.GhiChu);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi sửa phiếu nhập hàng: " + ex.Message);
            }
        }

        //Xoá  phiếu nhập hàng
        public bool Delete(PhieuNhapHangDTO pn)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_XoaPhieuNhapHang", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaPhieu", pn.MaPhieu);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi sửa phiếu nhập hàng: " + ex.Message);
            }
        }

        //Tìm kiếm
        public DataTable Search(string keyWord)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_TimKiemPhieuNhapHang", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TuKhoa", "%" + keyWord + "%");
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi tìm kiếm phiếu nhập hàng: " + ex.Message);
            }
        }
    }
}
