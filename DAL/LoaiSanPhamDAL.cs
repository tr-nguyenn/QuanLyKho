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
    public class LoaiSanPhamDAL
    {
        //Hàm lấy tất cả dữ liệu từ bảng loại sản phẩm
        public DataTable GetAll()
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    SqlCommand cmd = new SqlCommand("sp_getAllLoaiSanPham", conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Không thể lấy dữ liệu loại sản phẩm: " + ex.Message);
            }
        }

        //Hàm thêm loại sản phẩm
        public bool Insert(LoaiSanPhamDTO lsp)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_ThemLoaiSanPham", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TenLoai", lsp.TenLoai);
                    cmd.Parameters.AddWithValue("@GhiChu", lsp.GhiChu);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                   throw new Exception("Lỗi khi thêm loại sản phẩm: " + ex.Message);
            }
        }

        //Sửa loại sản phẩm
        public bool Update(LoaiSanPhamDTO lsp)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_SuaLoaiSanPham", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaLoai", lsp.MaLoai);
                    cmd.Parameters.AddWithValue("@TenLoai", lsp.TenLoai);
                    cmd.Parameters.AddWithValue("@GhiChu", lsp.GhiChu);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                   throw new Exception("Lỗi khi sửa loại sản phẩm: " + ex.Message);
            }
        }

        //Xoá loại sản phẩm
        public bool Delete(LoaiSanPhamDTO lsp)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_XoaLoaiSanPham", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaLoai", lsp.MaLoai);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("REFERENCE constraint"))
                {
                    throw new Exception("Không thể xoá loại sản phẩm do đang được tham chiếu ở bảng liên quan.");
                }
                else
                {
                    throw new Exception("Lỗi khi xoá loại sản phẩm: " + ex.Message);
                }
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
                    SqlCommand cmd = new SqlCommand("sp_TimKiemLoaiSanPham", conn);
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
                throw new Exception("Lỗi khi tìm kiếm loại sản phẩm: " + ex.Message);
            }
        }
    }
}
