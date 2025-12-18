using BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentTest
{
    [TestFixture]
    public class TaiKhoanBLLTests
    {
        #region khởi tạo 
        TaiKhoanBLL bll;

        [SetUp]
        public void Setup()
        {
            bll = new TaiKhoanBLL();
        }

        #endregion

        #region Test KiemTraDangNhap
        [Test]
        public void KiemTraDangNhap_EmptyEmail_ReturnsError()
        {
            var result = bll.KiemTraDangNhap("", "123456");
            Assert.AreEqual("Vui lòng nhập emai!l", result);
        }

        [Test]
        public void KiemTraDangNhap_InvalidEmailFormat_ReturnsError()
        {
            var result = bll.KiemTraDangNhap("abc.com", "123456");
            Assert.AreEqual("Email không đúng định dạng!", result);
        }

        [Test]
        public void KiemTraDangNhap_ShortPassword_ReturnsError()
        {
            var result = bll.KiemTraDangNhap("test@email.com", "123");
            Assert.AreEqual("Mật khẩu phải từ 6 ký tự trở lên!", result);
        }

        [Test]
        public void KiemTraDangNhap_ValidInput_ReturnsOK()
        {
            var result = bll.KiemTraDangNhap("test@email.com", "123456");
            Assert.AreEqual("OK", result);
        }

        #endregion

        #region  Test KiemTraEmail
        [Test]
        public void KiemTraEmail_Empty_ReturnsError()
        {
            var result = bll.KiemTraEmail("");
            Assert.AreEqual("Vui lòng nhập email!", result);
        }

        [Test]
        public void KiemTraEmail_InvalidFormat_ReturnsError()
        {
            var result = bll.KiemTraEmail("abc.com");
            Assert.AreEqual("Email không đúng định dạng!", result);
        }

        [Test]
        public void KiemTraEmail_Valid_ReturnsOK()
        {
            var result = bll.KiemTraEmail("user@test.com");
            Assert.AreEqual("OK", result);
        }
        #endregion

        #region Test KiemTraMatKhauMoi
        [Test]
        public void KiemTraMatKhauMoi_Empty_ReturnsError()
        {
            var result = bll.KiemTraMatKhauMoi("", "123456");
            Assert.AreEqual("Vui lòng nhập mật khẩu mới!", result);
        }

        [Test]
        public void KiemTraMatKhauMoi_ShortPassword_ReturnsError()
        {
            var result = bll.KiemTraMatKhauMoi("123", "123");
            Assert.AreEqual("Mật khẩu mới phải từ 6 ký tự trở lên!", result);
        }

        [Test]
        public void KiemTraMatKhauMoi_Mismatch_ReturnsError()
        {
            var result = bll.KiemTraMatKhauMoi("123456", "654321");
            Assert.AreEqual("Nhập lại nhật khẩu không khớp!", result);
        }

        [Test]
        public void KiemTraMatKhauMoi_Valid_ReturnsOK()
        {
            var result = bll.KiemTraMatKhauMoi("123456", "123456");
            Assert.AreEqual("OK", result);
        }
        #endregion
    }
}
