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
    public class KhachHangDAL
    {
        //Hàm lấy tất cả dữ liệu từ bảng khách hàng
        public DataTable GetAll()
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    SqlCommand cmd = new SqlCommand("sp_getAllKhachHang", conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Không thể lấy dữ liệu khách hàng: " + ex.Message);
            }
        }

        //Hàm thêm khách hàng
        public bool Insert(KhachHangDTO kh)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_ThemKhachHang", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TenKhachHang", kh.TenKhachHang);
                    cmd.Parameters.AddWithValue("@SoDienThoai", kh.SoDienThoai);
                    cmd.Parameters.AddWithValue("@DiaChi", kh.DiaChi);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {

                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new Exception("Số điện thoại khách hàng đã tồn tại!");
                else
                    throw new Exception("Lỗi khi thêm khách hàng: " + ex.Message);
            }
        }

        //Sửa khách hàng
        public bool Update(KhachHangDTO kh)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_SuaKhachHang", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaKhachHang", kh.MaKhachHang);
                    cmd.Parameters.AddWithValue("@TenKhachHang", kh.TenKhachHang);
                    cmd.Parameters.AddWithValue("@SoDienThoai", kh.SoDienThoai);
                    cmd.Parameters.AddWithValue("@DiaChi", kh.DiaChi);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                    throw new Exception("Lỗi khi sửa khách hàng: " + ex.Message);
            }
        }

        //Xoá khách hàng
        public bool Delete(KhachHangDTO kh)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_XoaKhachHang", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaKhachHang", kh.MaKhachHang);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("REFERENCE constraint"))
                {
                    throw new Exception("Không thể xoá nhân viên do đang được tham chiếu ở bảng liên quan.");
                }
                else
                {
                    throw new Exception("Lỗi khi xoá khách hàng: " + ex.Message);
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
                    SqlCommand cmd = new SqlCommand("sp_TimKiemKhachHang", conn);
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
