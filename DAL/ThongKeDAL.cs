using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ThongKeDAL
    {
        //Thống kê chi tiết nhập xuất theo ngày
        public DataTable LayThongKeChiTiet(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    SqlCommand cmd = new SqlCommand("sp_ThongKeChiTietNhapXuatTheoNgay", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                    cmd.Parameters.AddWithValue("@DenNgay", denNgay);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi lấy thống kê chi tiết: " + ex.Message);
            }
        }

        //Thống kê sản phẩm bán chạy
        public DataTable ThongKeSanPhamBanChay(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    SqlCommand cmd = new SqlCommand("sp_ThongKeMatHangBanChay", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                    cmd.Parameters.AddWithValue("@DenNgay", denNgay);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi lấy thống kê sản phẩm bán chạy: " + ex.Message);
            }
        }

        //Thống kê sản phẩm có số lượng tồn kho thấp
        public DataTable sp_ThongKeTonKhoThap()
        {
            try
            {
                using (SqlConnection conn = SqlConnectionData.Connect())
                {
                    SqlCommand cmd = new SqlCommand("sp_ThongKeTonKhoThap", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi khi lấy thống kê sản phẩm có số lượng tồn kho thấp: " + ex.Message);
            }
        }
    }
}
