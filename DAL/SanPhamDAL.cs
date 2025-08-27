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
    public class SanPhamDAL
    {
        //Hàm lấy tất cả dữ liệu từ bảng  sản phẩm
        public DataTable GetAll()
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    SqlCommand cmd = new SqlCommand("sp_getAllSanPham", conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Không thể lấy dữ liệu sản phẩm: " + ex.Message);
            }
        }

        //Hàm lấy sản phẩm theo mã loại
        public DataTable GetSanPhamTheoLoai(string maLoai)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    SqlCommand cmd = new SqlCommand("sp_getSanPhamTheoLoai", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaLoai", maLoai);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Không thể lấy sản phẩm theo loại: " + ex.Message);
            }
        }

        //Hàm thêm  sản phẩm
        public bool Insert(SanPhamDTO sp)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_ThemSanPham", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TenSanPham", sp.TenSanPham);
                    cmd.Parameters.AddWithValue("@GiaNhap", sp.GiaNhap);
                    cmd.Parameters.AddWithValue("@GiaXuat", sp.GiaXuat);
                    cmd.Parameters.AddWithValue("@MaLoai", sp.MaLoai);
                    cmd.Parameters.AddWithValue("@TrangThai", sp.TrangThai);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi thêm sản phẩm: " + ex.Message);
            }
        }

        //Sửa  sản phẩm
        public bool Update(SanPhamDTO sp)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_SuaSanPham", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaSanPham", sp.MaSanPham);
                    cmd.Parameters.AddWithValue("@TenSanPham", sp.TenSanPham);
                    cmd.Parameters.AddWithValue("@GiaNhap", sp.GiaNhap);
                    cmd.Parameters.AddWithValue("@GiaXuat", sp.GiaXuat);
                    cmd.Parameters.AddWithValue("@MaLoai", sp.MaLoai);
                    cmd.Parameters.AddWithValue("@TrangThai", sp.TrangThai);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi sửa sản phẩm: " + ex.Message);
            }
        }

        //Xoá  sản phẩm
        public bool Delete(SanPhamDTO sp)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_XoaSanPham", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaSanPham", sp.MaSanPham);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi sửa sản phẩm: " + ex.Message);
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
                    SqlCommand cmd = new SqlCommand("sp_TimKiemSanPham", conn);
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
                throw new Exception("Lỗi khi tìm kiếm sản phẩm: " + ex.Message);
            }
        }
    }
}
