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
    public class PhieuXuatHangDAL
    {
        //Hàm lấy tất cả dữ liệu phiếu nhập hàng
        public DataTable GetALL()
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    SqlCommand cmd = new SqlCommand("sp_GetAllPhieuXuat", conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy dữ liệu phiếu nhập hàng: " + ex.Message);
            }
        }

        //Hàm thêm  phiếu nhập hàng
        public bool Insert(PhieuXuatHangDTO px)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_ThemPhieuXuatHang", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaNhanVien", px.MaNhanVien);
                    cmd.Parameters.AddWithValue("@MaKhachHang", px.MaKhachHang);
                    cmd.Parameters.AddWithValue("@NgayTao", px.NgayTao);
                    cmd.Parameters.AddWithValue("@GhiChu", px.GhiChu);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi thêm phiếu nhập hàng: " + ex.Message);
            }
        }

        //Sửa  phiếu nhập hàng
        public bool Update(PhieuXuatHangDTO px)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_SuaPhieuXuatHang", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaPhieu", px.MaPhieu);
                    cmd.Parameters.AddWithValue("@MaNhanVien", px.MaNhanVien);
                    cmd.Parameters.AddWithValue("@MaKhachHang", px.MaKhachHang);
                    cmd.Parameters.AddWithValue("@NgayTao", px.NgayTao);
                    cmd.Parameters.AddWithValue("@GhiChu", px.GhiChu);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi sửa phiếu nhập hàng: " + ex.Message);
            }
        }

        //Xoá  phiếu nhập hàng
        public bool Delete(PhieuXuatHangDTO px)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_XoaPhieuXuatHang", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaPhieu", px.MaPhieu);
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
                    SqlCommand cmd = new SqlCommand("sp_TimKiemPhieuXuatHang", conn);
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

        //Tính doanh thu theo ngày
        public decimal TinhDoanhThuTheoNgay(DateTime ngay)
        {
            using (SqlConnection conn = SqlConnectionData.Connect())
            {
                using (SqlCommand cmd = new SqlCommand("sp_TinhDoanhThuTheoNgay", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Ngay", ngay.Date);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return reader.IsDBNull(0) ? 0 : Convert.ToDecimal(reader[0]);
                        }
                    }
                }
            }
            return 0;
        }

        //Tính doanh thu theo tháng
        public DataTable TinhDoanhThuTheoThang(int nam)
        {
            using (SqlConnection conn = SqlConnectionData.Connect())
            {
                SqlCommand cmd = new SqlCommand("sp_TinhDoanhThuTheoThang", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nam", nam);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public DataTable GetPhieuXuatVaKhachHang(string maPhieu)
        {

            DataTable dt = new DataTable();

            using (SqlConnection conn = SqlConnectionData.Connect())
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_GetThongTinPhieuXuat", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@maPhieu", maPhieu);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi truy vấn dữ liệu: " + ex.Message);
                }
            }
            return dt;
        }
    }
}
