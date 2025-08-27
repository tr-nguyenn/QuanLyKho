using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using DTO;

namespace GiaTienSport
{
    public partial class frm_Main : Form
    {
        // Khai báo biến để đổi màu cho button
        private Button currentButton = null;
        private Color defaultColor;
        private Color selectedColor = Color.FromArgb(26, 32, 42);


        private TaiKhoanDTO taiKhoan;  // khai báo biến toàn cục
        public frm_Main(TaiKhoanDTO tk)
        {
            InitializeComponent();
            this.taiKhoan = tk;
        }

        //btn Close (đóng ứng dụng)
        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // btn log out (Đăng xuất)
        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không!", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                //Ẩn form chính
                this.Hide();

                //Hiện lại form đăng nhập
                frmLogin loign = new frmLogin();
                loign.Show();

                // Đóng form chính sau khi loginForm chạy (khi người dùng tắt loginForm)
                this.Close();
            }
        }


        //Hàm phân quyền người dùng 
        public void PhanQuyenNhanVien()
        {
            btnQuanLyNhanVien.Enabled = false;
            btnBaoCaoVsThongKe.Enabled = false;
            btnQuanLyTonKho.Enabled = false;
        }

        // Form load
        private void frm_Main_Load(object sender, EventArgs e)
        {
            OpenChildForm(new frm_Home(taiKhoan));
            defaultColor = btnQuanLyNhanVien.BackColor; // Lưu lại màu mặc định
        }

        #region takbar
        //Phóng to màn hình
        private void btnMaximizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            btnPhongTo.Visible = false;
            btnThuNho.Visible = true;
        }

        //Thu nhỏ màn hình
        private void btnThuNho_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
            btnThuNho.Visible = false;
            btnPhongTo.Visible=true;
        }

        //	Thu nhỏ xuống taskbar
        private void btnThuManHinh_Click(object sender, EventArgs e)
        {
            this.WindowState=FormWindowState.Minimized;
        }
        #endregion

        #region di chuyển form manin
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int IParam);

        private void BarranTitulo_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
        #endregion

        #region btn mở from
        //Hàm mở form
        private void OpenChildForm(Form childForm)
        {
            panelContainer.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.StartPosition = FormStartPosition.Manual;
            childForm.Dock = DockStyle.None;

            panelContainer.Controls.Add(childForm);
            childForm.Show();

            // Canh giữa ngang
            int x = (panelContainer.Width - childForm.Width) / 2;
            // Cách trên cố định 10px
            int y = 10;

            childForm.Location = new Point(Math.Max(0, x), y);

            // Nếu panelContent resize vẫn giữ canh giữa ngang
            panelContainer.Resize += (s, e) =>
            {
                int nx = (panelContainer.Width - childForm.Width) / 2;
                childForm.Location = new Point(Math.Max(0, nx), y);
            };
        }

        //Đổi màu btn
        public void SetSelectedButton(Button clickedButton)
        {
            if (defaultColor == Color.Empty)
            {
                defaultColor = clickedButton.BackColor;
            }

            if (currentButton != null && currentButton != clickedButton)
            {
                currentButton.BackColor = defaultColor;
            }

            clickedButton.BackColor = selectedColor;
            currentButton = clickedButton;
        }

        //btn Home
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Nếu có nút nào đang được chọn thì trả về màu gốc
            if (currentButton != null)
            {
                currentButton.BackColor = defaultColor;
                currentButton = null;
            }

            OpenChildForm(new frm_Home(taiKhoan));
        }

        //btn Quản lý nhân viên
        private void button1_Click(object sender, EventArgs e)
        {
            SetSelectedButton(btnQuanLyNhanVien); //Gọi hàm đổi màu
            OpenChildForm(new frm_QuanLyNhanVien());

        }

        //btn Quản lý khách hàng
        private void btnQuanLyKhachHang_Click(object sender, EventArgs e)
        {
            SetSelectedButton(btnQuanLyKhachHang); //Gọi hàm đổi màu
            OpenChildForm(new frm_QuanLyKhachHang());
        }


        //btn Quản lý loại sản phẩm
        private void button2_Click(object sender, EventArgs e)
        {
            SetSelectedButton(btnQuanLyLoaiSanPham);
            OpenChildForm(new frm_QuanLyLoaiSanPham());
        }

        //btn Quản lý sản phẩm
        private void btnQuanLySanPham_Click(object sender, EventArgs e)
        {
            SetSelectedButton(btnQuanLySanPham);
            OpenChildForm(new frm_QuanLySanPham());
        }

        //btn Quản lý nhập hàng
        private void btnQuanLyNhapHang_Click(object sender, EventArgs e)
        {
            SetSelectedButton(btnQuanLyNhapHang);
            OpenChildForm(new frm_QuanLyNhapHang(taiKhoan));
        }

        //btn Quản lý xuất hàng
        private void btnQuanLyXuatHang_Click(object sender, EventArgs e)
        {
            SetSelectedButton(btnQuanLyXuatHang);
            OpenChildForm(new frm_QuanLyXuatHang(taiKhoan));
        }

        //btn Quản lý tồn kho
        private void btnQuanLyTonKho_Click(object sender, EventArgs e)
        {
            SetSelectedButton(btnQuanLyTonKho);
            OpenChildForm(new frm_QuanLyTonKho());
        }

        // btn Báo cáo và thống kê
        private void btnBaoCaoVsThongKe_Click(object sender, EventArgs e)
        {
            SetSelectedButton(btnBaoCaoVsThongKe);
            OpenChildForm(new frm_BaoCaovaThongKe());
        }

        #endregion
    }
}
