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
    public class NhanVienDAL: SqlConnectionData
    {
        //Hàm lấy tất cả dữ liệu từ bảng nhân viên
        public DataTable GetAll()
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    SqlCommand cmd = new SqlCommand("sp_getAllNhanVien", conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch(SqlException ex) {
                throw new Exception("Không thể lấy dữ liệu nhân viên: " + ex.Message);
            }
        }

        //Hàm thêm nhân viên
        public bool Insert(NhanVienDTO nv)
        {
            try
            {
                using(SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_ThemNhanVien", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
                    cmd.Parameters.AddWithValue("@Email", nv.Email);
                    cmd.Parameters.AddWithValue("@MatKhau", nv.MatKhau);
                    cmd.Parameters.AddWithValue("@VaiTro", nv.VaiTro);
                    cmd.Parameters.AddWithValue("@TrangThai", nv.TrangThai);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new Exception("Email đã tồn tại!");
                else
                    throw new Exception("Lỗi khi thêm nhân viên: " + ex.Message);
            }
        }

        //Sửa nhân viên
        public bool Update(NhanVienDTO nv)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_UpdateNhanVien", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
                    cmd.Parameters.AddWithValue("@Email", nv.Email);
                    cmd.Parameters.AddWithValue("@MatKhau", nv.MatKhau);
                    cmd.Parameters.AddWithValue("@VaiTro", nv.VaiTro);
                    cmd.Parameters.AddWithValue("@TrangThai", nv.TrangThai);
                    cmd.Parameters.AddWithValue("@Ma", nv.MaNhanVien);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new Exception("Email đã tồn tại!");
                else
                    throw new Exception("Lỗi khi sửa nhân viên: " + ex.Message);
            }
        }

        //Xoá nhân viên
        public bool Delete(NhanVienDTO nv)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_DeleteNhanVien", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaNhanVien", nv.MaNhanVien);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                // Nếu lỗi do ràng buộc khóa ngoại
                if (ex.Message.Contains("REFERENCE constraint"))
                {
                    throw new Exception("Không thể xoá nhân viên do đang được tham chiếu ở bảng liên quan.");
                }
                else
                {
                    throw new Exception("Lỗi khi xoá nhân viên: " + ex.Message);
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
                    SqlCommand cmd = new SqlCommand("sp_TimKiemNhanVien", conn);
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
                throw new Exception("Lỗi khi tìm kiếm nhân viên: " + ex.Message);
            }
        }
    }
}
