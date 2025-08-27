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
    public class TonKhoDAL
    {
        //Hàm lấy tất cả dữ liệu từ bảng tồn kho
        public DataTable GetAll()
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    SqlCommand cmd = new SqlCommand("sp_GetAllHangTonKho", conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Không thể lấy dữ liệu tồn kho: " + ex.Message);
            }
        }

        //Hàm thêm tồn kho
        public bool Insert(TonKhoDTO tk)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_ThemTonKho", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaSanPham", tk.MaSanPham);
                    cmd.Parameters.AddWithValue("@Size", tk.Size);
                    cmd.Parameters.AddWithValue("@SoLuongTon", tk.SoLuongTon);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi thêm tồn kho: " + ex.Message);
            }
        }

        //Sửa tồn kho
        public bool Update(TonKhoDTO tk)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_SuaTonKho", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaSanPham", tk.MaSanPham);
                    cmd.Parameters.AddWithValue("@Size", tk.Size);
                    cmd.Parameters.AddWithValue("@SoLuongTon", tk.SoLuongTon);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi sửa tồn kho: " + ex.Message);
            }
        }

        //Xoá tồn kho
        public bool Delete(TonKhoDTO tk)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_XoaTonKho", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaSanPham", tk.MaSanPham);
                    cmd.Parameters.AddWithValue("@Size", tk.Size);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi xoá tồn kho: " + ex.Message);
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
                    SqlCommand cmd = new SqlCommand("sp_TimKiemTonKho", conn);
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
                throw new Exception("Lỗi khi tìm kiếm tồn kho: " + ex.Message);
            }
        }
    }
}
