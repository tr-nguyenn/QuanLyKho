using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class ChiTietPhieuNhapDAL
    {
        //Get All
        public DataTable GetAll(string maPhieu)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    SqlCommand cmd = new SqlCommand("sp_GetAllChiTietPhieuNhap", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Không thể lấy dữ liệu chi tiết phiếu bán hàng: " + ex.Message);
            }
        }

        //Get Size theo sản phẩm
        public DataTable GetSizeTheoSanPham(string maSanPham)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    SqlCommand cmd = new SqlCommand("sp_GetSizeTheoSanPham", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaSanPham", maSanPham);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Không thể lấy dữ liệu size của sản phẩm: " + ex.Message);
            }
        }

        //Hàm thêm chi tiết phiếu nhập hàng
        public bool Insert(ChiTietPhieuNhapDTO ctp)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_ThemChiTietPhieuNhap", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaPhieu", ctp.MaPhieu);
                    cmd.Parameters.AddWithValue("@MaSanPham", ctp.MaSanPham);
                    cmd.Parameters.AddWithValue("@Size", ctp.Size);
                    cmd.Parameters.AddWithValue("@SoLuong", ctp.SoLuong);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi thêm chi tiết phiếu nhập hàng: " + ex.Message);
            }
        }

        //Hàm sửa chi tiết phiếu nhập hàng
        public bool Update(ChiTietPhieuNhapDTO ctp)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_SuaChiTietPhieuNhap", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", ctp.ID);
                    cmd.Parameters.AddWithValue("@SoLuongMoi", ctp.SoLuong);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi thêm chi tiết phiếu nhập hàng: " + ex.Message);
            }
        }

        // Hàm xoá chi tiết phiếu nhập hàng
        public bool Delete(ChiTietPhieuNhapDTO ctp)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_XoaChiTietPhieuNhap", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", ctp.ID);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi xoá chi tiết phiếu nhập hàng: " + ex.Message);
            }
        }

        //Tìm kiếm chi tiết phiếu bán hàng
        public DataTable Search(string keyWord)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_TimKiemChiTietPhieuNhapHang", conn);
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
                throw new Exception("Lỗi khi tìm kiếm khách hàng: " + ex.Message);
            }
        }
    }
}
