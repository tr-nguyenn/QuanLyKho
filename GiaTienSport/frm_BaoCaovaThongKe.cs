using BLL;
using Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GiaTienSport
{
    public partial class frm_BaoCaovaThongKe : Form
    {
        private ThongKeBLL thongKeBLL = new ThongKeBLL();
        public frm_BaoCaovaThongKe()
        {
            InitializeComponent();
        }

        //btn thống kê chi tiết nhập xuất
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            DataTable dt = thongKeBLL.LayThongKeChiTietTheoNgay(tuNgay, denNgay);

            dgvChiTiet.DataSource = dt;

            DataGridViewHelper.DinhDangGridThongKeNhapXuat(dgvChiTiet);
        }

        //btn Thống kê sản phẩm bán chạy
        private void btnThongKeSPBanChay_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;
            DataTable dt = thongKeBLL.LaySanPhamBanChay(tuNgay, denNgay);
            dgvChiTiet.DataSource = dt;
            DataGridViewHelper.DinhDangDRVSanPhamBanChay(dgvChiTiet);
        }

        //btn Thống kê sản phẩm tồn kho thấp
        private void button2_Click(object sender, EventArgs e)
        {
            DataTable dt = thongKeBLL.SanPhamTonKhoThap();
            dgvChiTiet.DataSource = dt;
            DataGridViewHelper.DinhDangDGVTonKhoThap(dgvChiTiet);
        }
    }
}
