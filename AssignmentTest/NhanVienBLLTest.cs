using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentTest
{
    [TestFixture]
    public class NhanVienBLLTest
    {
        #region Khởi tạo
        private NhanVienBLL bll;

        [SetUp]
        public void Setup()
        {
            bll = new NhanVienBLL();
        }
        #endregion

        #region Test KiemTraInput
        [Test]
        public void KiemTraInput_EmptyHoTen_ReturnsError()
        {
            var nv = new NhanVienDTO { HoTen = "", Email = "test@example.com", MatKhau = "123456" };
            var result = bll.KiemTraInput(nv, "123456");
            Assert.That(result, Is.EqualTo("Họ và tên không được bỏ trống!"));
        }

        [Test]
        public void KiemTraInput_InvalidEmail_ReturnsError()
        {
            var nv = new NhanVienDTO { HoTen = "Nguyen Van A", Email = "invalidEmail", MatKhau = "123456" };
            var result = bll.KiemTraInput(nv, "123456");
            Assert.That(result, Is.EqualTo("Email không hợp lệ!"));
        }

        [Test]
        public void KiemTraInput_ShortPassword_ReturnsError()
        {
            var nv = new NhanVienDTO { HoTen = "Nguyen Van A", Email = "test@example.com", MatKhau = "123" };
            var result = bll.KiemTraInput(nv, "123");
            Assert.That(result, Is.EqualTo("Mật khẩu phải có ít nhất 6 kí tự!"));
        }

        [Test]
        public void KiemTraInput_PasswordMismatch_ReturnsError()
        {
            var nv = new NhanVienDTO { HoTen = "Nguyen Van A", Email = "test@example.com", MatKhau = "123456" };
            var result = bll.KiemTraInput(nv, "654321");
            Assert.That(result, Is.EqualTo("Xác nhận mật khẩu không trùng khớp!"));
        }

        [Test]
        public void KiemTraInput_ValidInput_ReturnsOK()
        {
            var nv = new NhanVienDTO { HoTen = "Nguyen Van A", Email = "test@example.com", MatKhau = "123456" };
            var result = bll.KiemTraInput(nv, "123456");
            Assert.That(result, Is.EqualTo("OK"));
        }
        #endregion

        #region Test ThemNhanVien
        [Test]
        public void ThemNhanVien_EmptyHoTen_ReturnsInputError()
        {
            var nv = new NhanVienDTO { HoTen = "", Email = "test@example.com", MatKhau = "123456" };
            var result = bll.ThemNhanVien(nv, "123456");
            Assert.That(result, Is.EqualTo("Họ và tên không được bỏ trống!"));
        }

        [Test]
        public void ThemNhanVien_InvalidEmail_ReturnsInputError()
        {
            var nv = new NhanVienDTO { HoTen = "Nguyen Van A", Email = "invalidEmail", MatKhau = "123456" };
            var result = bll.ThemNhanVien(nv, "123456");
            Assert.That(result, Is.EqualTo("Email không hợp lệ!"));
        }

        [Test]
        public void ThemNhanVien_ShortPassword_ReturnsInputError()
        {
            var nv = new NhanVienDTO { HoTen = "Nguyen Van A", Email = "test@example.com", MatKhau = "123" };
            var result = bll.ThemNhanVien(nv, "123");
            Assert.That(result, Is.EqualTo("Mật khẩu phải có ít nhất 6 kí tự!"));
        }

        [Test]
        public void ThemNhanVien_PasswordMismatch_ReturnsInputError()
        {
            var nv = new NhanVienDTO { HoTen = "Nguyen Van A", Email = "test@example.com", MatKhau = "123456" };
            var result = bll.ThemNhanVien(nv, "654321");
            Assert.That(result, Is.EqualTo("Xác nhận mật khẩu không trùng khớp!"));
        }
        #endregion

        #region Test UpdateNhanVien
        [Test]
        public void UpdateNhanVien_EmptyHoTen_ReturnsInputError()
        {
            var nv = new NhanVienDTO { HoTen = "", Email = "test@example.com", MatKhau = "123456" };
            var result = bll.UpdateNhanVien(nv, "123456");
            Assert.That(result, Is.EqualTo("Họ và tên không được bỏ trống!"));
        }

        [Test]
        public void UpdateNhanVien_InvalidEmail_ReturnsInputError()
        {
            var nv = new NhanVienDTO { HoTen = "Nguyen Van A", Email = "invalidEmail", MatKhau = "123456" };
            var result = bll.UpdateNhanVien(nv, "123456");
            Assert.That(result, Is.EqualTo("Email không hợp lệ!"));
        }

        [Test]
        public void UpdateNhanVien_ShortPassword_ReturnsInputError()
        {
            var nv = new NhanVienDTO { HoTen = "Nguyen Van A", Email = "test@example.com", MatKhau = "123" };
            var result = bll.UpdateNhanVien(nv, "123");
            Assert.That(result, Is.EqualTo("Mật khẩu phải có ít nhất 6 kí tự!"));
        }

        [Test]
        public void UpdateNhanVien_PasswordMismatch_ReturnsInputError()
        {
            var nv = new NhanVienDTO { HoTen = "Nguyen Van A", Email = "test@example.com", MatKhau = "123456" };
            var result = bll.UpdateNhanVien(nv, "654321");
            Assert.That(result, Is.EqualTo("Xác nhận mật khẩu không trùng khớp!"));
        }
        #endregion
    }
}
