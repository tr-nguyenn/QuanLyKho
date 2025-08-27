using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class TaiKhoanDAL:SqlConnectionData
    {
        //Check đăng nhập
        public TaiKhoanDTO DangNhap(string email, string matkhau)
        {
            try
            {
                using(SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_login", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@MatKhau", matkhau);
                    using(SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new TaiKhoanDTO
                            {
                                MaNhanVien = reader["MaNhanVien"].ToString(),
                                Email = email,
                                HoTen = reader["Hoten"].ToString(),
                                VaiTro = Convert.ToBoolean(reader["VaiTro"]),
                                TrangThai = Convert.ToBoolean(reader["TrangThai"])
                            };
                        }
                        else
                        {
                            return null; //Đăng nhập thất bại
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                throw new Exception("Lỗi khi đăng nhập: " + ex.Message);
            }
        }


        //2. Đổi mật khẩu
        // Kiểm tra email có tồn tại trong SQL hay không
        public bool CheckEmailTontai(string email)
        {
            try
            {
                using(SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_kiemTraEmailTonTai", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Email", email);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0; // Trả về true nếu email tồn tại, false nếu không
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi kiểm tra email: " + ex.Message);
            }
        }

        // Đổi mật khẩu
        public bool DoiMatKhau(string email, string matKhauMoi)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_ChangePassword", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@MatKhau", matKhauMoi);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0; // Trả về true nếu đổi mật khẩu thành công
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi đổi mật khẩu: " + ex.Message);
            }
        }
    }
}
