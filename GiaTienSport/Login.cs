using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DTO;
using System.Runtime.InteropServices; //
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace GiaTienSport
{
    public partial class frmLogin : Form
    {
        TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();
        public frmLogin()
        {
            InitializeComponent();
        }

        #region kéo form, thu nhỏ, close
        // Cho phép kéo form
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        // Sự kiện để kéo form
        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        //Nút thu nhỏ
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        // Close
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        #endregion

        //Hiện thị mật khẩu
        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            if(chkHienMatKhau.Checked)
            {
                txtMatKhau.PasswordChar = '\0'; // Hiển thị mật khẩu
            }
            else
            {
                txtMatKhau.PasswordChar = '●'; // Ẩn mật khẩu bằng ký tự '●'
            }
        }

        //btn Đăng nhập
        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string ketQua = taiKhoanBLL.DangNhap(txtEmail.Text, txtMatKhau.Text, out TaiKhoanDTO nv);
                if (ketQua == "OK")
                {
                    // ✅ Xác định vai trò dạng chuỗi
                    string vaiTro = nv.VaiTro ? "QuanLy" : "NhanVien";
                    switch (vaiTro)
                    {
                        case "QuanLy":
                            {
                                //frmLoanding loading = new frmLoanding();
                                //DialogResult result = loading.ShowDialog(); // chờ loading

                                MessageBox.Show("Đăng nhập thành công với vai trò quản lý!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                this.Hide();
                                frm_Main frm = new frm_Main(nv);
                                frm.Show();
                                return;
                            }

                        case "NhanVien":
                            {
                                // frmLoanding loading = new frmLoanding();
                                //DialogResult result = loading.ShowDialog(); // chờ loading

                                MessageBox.Show("Đăng nhập thành công với vai trò nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                this.Hide();
                                frm_Main frm = new frm_Main(nv);
                                frm.PhanQuyenNhanVien(); // ✅ gọi hàm phân quyền nếu bạn tách riêng
                                frm.Show();
                                return;
                            }

                        default:
                            {
                                MessageBox.Show("Không xác định được vai trò!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                break;
                            }
                    }
                }
                else
                {
                    MessageBox.Show(ketQua, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Quên mật khẩu
        private void btnQuenMatKhau_Click(object sender, EventArgs e)
        {
            this.Hide();
            frm_XacThucEmail frm_XacThuc = new frm_XacThucEmail();
            frm_XacThuc.Show();
        }
    }
}
