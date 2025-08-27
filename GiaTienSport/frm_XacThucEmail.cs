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
using Helpers;

namespace GiaTienSport
{
    public partial class frm_XacThucEmail : Form
    {
        TaiKhoanBLL tkBLL = new TaiKhoanBLL();
        string otpCode;
        public frm_XacThucEmail()
        {
            InitializeComponent();
        }

        //Kiểm tra xem email có tồn tại trong hệ thống không và gửi mã OTP nếu có
        private void btnGuiOTP_Click(object sender, EventArgs e)
        {
            try
            {
                string email = txtEmail.Text.Trim();
                string result = tkBLL.GuiXacThucEmail(email);
                if (result == "OK")
                {
                    otpCode = EmailHelper.SendOTP(email);
                    MessageBox.Show("Mã xác thực đã được gửi đến email của bạn. Vui lòng kiểm tra hộp thư đến.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }


        //Xác thực mã OTP và chuyển sang form đổi mật khẩu nếu thành công
        private void btnXacThuc_Click(object sender, EventArgs e)
        {
            if (txtOTP.Text == otpCode)
            {
                frm_DoiMatKhau doiMK = new frm_DoiMatKhau(txtEmail.Text);
                doiMK.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Mã OTP không chính xác.", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
