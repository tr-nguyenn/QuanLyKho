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

namespace GiaTienSport
{
    public partial class frm_DoiMatKhau : Form
    {
        TaiKhoanBLL tkBLL = new TaiKhoanBLL();
        string email;
        public frm_DoiMatKhau(string userEmail)
        {
            InitializeComponent();
            email = userEmail;
        }

        // btn Đổi mật khẩu nếu người dùng đã nhập đúng mật khẩu mới và xác nhận mật khẩu thì sẽ chuyển sang form đăng nhập
        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string matKhauMoi = txtMatKhauMoi.Text.Trim();
                string xacNhanMatKhau = txtXacNhan.Text.Trim();
                string result = tkBLL.DoiMatKhau(matKhauMoi, xacNhanMatKhau, email);
                if (result == "OK")
                {
                    MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmLogin login = new frmLogin();
                    login.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
