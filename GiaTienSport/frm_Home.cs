using BLL;
using DTO;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GiaTienSport
{
    public partial class frm_Home : Form
    {
        SanPhamBLL sanPhamBLL = new SanPhamBLL();
        NhanVienBLL nhanVienBLL = new NhanVienBLL();
        PhieuXuatHangBLL phieuBLL = new PhieuXuatHangBLL();


        private TaiKhoanDTO taiKhoan;
        public frm_Home(TaiKhoanDTO tk)
        {
            InitializeComponent();
            taiKhoan = tk;

            lblTen.Text = taiKhoan.HoTen;
            lblVaiTro.Text = taiKhoan.VaiTro ? "Vai trò: Quản lý" : "Vai trò: Nhân viên";
        }

        private void frm_Home_Load(object sender, EventArgs e)
        {
            timerClock.Start(); // bắt đầu đếm giờ
            //picAvata.MakeCircular(4, Color.White); 
            LoadDashboard();
            LoadBieuDoDoanhThuVaLoiNhuan(DateTime.Now.Year);
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
            lblDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        //Load doanh thu, số lượng sản phẩm và nhân viên
        private void LoadDashboard()
        {
            try
            {
                lblTongSanPham.Text = sanPhamBLL.GetALLSanPham().Rows.Count.ToString();
                lblSoLuongNhanVien.Text = nhanVienBLL.GetALLNhanVien().Rows.Count.ToString();
                DateTime ngayHomNay = DateTime.Now.Date; // Chỉ lấy ngày, bỏ giờ
                decimal doanhThu = phieuBLL.TinhDoanhThuTheoNgay(ngayHomNay);
                lblDoanhThuHomNay.Text = doanhThu.ToString("N0") + " VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu Dashboard: " + ex.Message);
            }
        }

        //Load doanh thu theo tháng
        private void LoadBieuDoDoanhThuVaLoiNhuan(int nam)
        {
            DataTable dt = phieuBLL.GetDoanhThuTheoThang(nam);

            chartDoanhThu.Series.Clear();
            chartDoanhThu.Titles.Clear();
            chartDoanhThu.ChartAreas[0].AxisX.Title = "Tháng";
            chartDoanhThu.ChartAreas[0].AxisY.Title = "VNĐ";

            // Series 1: Doanh thu
            Series seriesDoanhThu = new Series("Doanh thu");
            seriesDoanhThu.ChartType = SeriesChartType.Column;
            seriesDoanhThu.Color = Color.DodgerBlue;
            seriesDoanhThu.IsValueShownAsLabel = true;

            // Series 2: Lợi nhuận
            Series seriesLoiNhuan = new Series("Lợi nhuận");
            seriesLoiNhuan.ChartType = SeriesChartType.Column;
            seriesLoiNhuan.Color = Color.Orange;
            seriesLoiNhuan.IsValueShownAsLabel = true;

            foreach (DataRow row in dt.Rows)
            {
                int thang = Convert.ToInt32(row["Thang"]);
                decimal doanhThu = Convert.ToDecimal(row["TongDoanhThu"]);
                decimal loiNhuan = Convert.ToDecimal(row["LoiNhuan"]);

                seriesDoanhThu.Points.AddXY("Tháng " + thang, doanhThu);
                seriesLoiNhuan.Points.AddXY("Tháng " + thang, loiNhuan);
            }
            chartDoanhThu.Series.Add(seriesDoanhThu);
            chartDoanhThu.Series.Add(seriesLoiNhuan);
            chartDoanhThu.Titles.Add("Biểu đồ Doanh thu và Lợi nhuận theo tháng");
        }
    }

    public static class PictureBoxExtensions
    {
        public static void MakeCircular(this PictureBox pic, int borderWidth = 4, Color? borderColor = null)
        {
            if (pic.Image == null) return;

            Bitmap bmp = new Bitmap(pic.Width, pic.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Vẽ hình tròn chứa ảnh
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddEllipse(0, 0, pic.Width - 1, pic.Height - 1);
                    g.SetClip(path);

                    // Vẽ ảnh thu gọn theo viền
                    g.DrawImage(pic.Image, new Rectangle(0, 0, pic.Width, pic.Height));

                    // Vẽ viền
                    using (Pen pen = new Pen(borderColor ?? Color.White, borderWidth))
                    {
                        g.ResetClip(); // bỏ clipping để vẽ viền
                        g.DrawEllipse(pen, borderWidth / 2f, borderWidth / 2f, pic.Width - borderWidth, pic.Height - borderWidth);
                    }
                }
            }

            // Gán ảnh mới đã bo tròn
            pic.Image = bmp;

            // Set vùng hiển thị tròn
            GraphicsPath regionPath = new GraphicsPath();
            regionPath.AddEllipse(0, 0, pic.Width, pic.Height);
            pic.Region = new Region(regionPath);
        }
    }
}
