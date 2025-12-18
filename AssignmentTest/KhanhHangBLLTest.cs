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
    public class KhanhHangBLLTest
    {
        #region Khởi tạo
        private KhachHangBLL bll;
        [SetUp]
        public void Setup()
        {
            bll = new KhachHangBLL();
        }
        #endregion

        #region Test KiemTraInput
        [Test]
        public void KiemTraInput_EmptyTenKhachHang_ReturnsError()
        {
            var kh = new KhachHangDTO { TenKhachHang = "", SoDienThoai = "0123456789", DiaChi = "Hanoi" };
            var result = bll.KiemTraInput(kh);
            Assert.That(result, Is.EqualTo("Họ và tên khách hàng không được bỏ trống!"));
        }

        [Test]
        public void KiemTraInput_EmptySoDienThoai_ReturnsError()
        {
            var kh = new KhachHangDTO { TenKhachHang = "Nguyen Van A", SoDienThoai = "", DiaChi = "Hanoi" };
            var result = bll.KiemTraInput(kh);
            Assert.That(result, Is.EqualTo("Số điện thoại khách hàng không được bỏ trống!"));
        }

        [Test]
        public void KiemTraInput_InvalidSoDienThoaiLength_ReturnsError()
        {
            var kh = new KhachHangDTO { TenKhachHang = "Nguyen Van A", SoDienThoai = "01234", DiaChi = "Hanoi" };
            var result = bll.KiemTraInput(kh);
            Assert.That(result, Is.EqualTo("Số điện thoại phải 10 số!"));
        }

        [Test]
        public void KiemTraInput_EmptyDiaChi_ReturnsError()
        {
            var kh = new KhachHangDTO { TenKhachHang = "Nguyen Van A", SoDienThoai = "0123456789", DiaChi = "" };
            var result = bll.KiemTraInput(kh);
            Assert.That(result, Is.EqualTo("Vui lòng nhập địa chỉ của khách hàng!"));
        }

        [Test]
        public void KiemTraInput_ValidInput_ReturnsOK()
        {
            var kh = new KhachHangDTO { TenKhachHang = "Nguyen Van A", SoDienThoai = "0123456789", DiaChi = "Hanoi" };
            var result = bll.KiemTraInput(kh);
            Assert.That(result, Is.EqualTo("OK"));
        }
        #endregion

        #region Test ThemKhachHang
        [Test]
        public void ThemKhachHang_TenKhachHangRong_ReturnsError()
        {
            var kh = new KhachHangDTO
            {
                TenKhachHang = "",
                SoDienThoai = "0123456789",
                DiaChi = "Hanoi"
            };

            var result = bll.ThemKhachHang(kh);

            Assert.That(result, Is.EqualTo("Họ và tên khách hàng không được bỏ trống!"));
        }

        [Test]
        public void ThemKhachHang_SoDienThoaiSaiDoDai_ReturnsError()
        {
            var kh = new KhachHangDTO
            {
                TenKhachHang = "Nguyen Van A",
                SoDienThoai = "01234",
                DiaChi = "Hanoi"
            };

            var result = bll.ThemKhachHang(kh);

            Assert.That(result, Is.EqualTo("Số điện thoại phải 10 số!"));
        }

        [Test]
        public void ThemKhachHang_DiaChiRong_ReturnsError()
        {
            var kh = new KhachHangDTO
            {
                TenKhachHang = "Nguyen Van A",
                SoDienThoai = "0123456789",
                DiaChi = ""
            };

            var result = bll.ThemKhachHang(kh);

            Assert.That(result, Is.EqualTo("Vui lòng nhập địa chỉ của khách hàng!"));
        }
        #endregion

        #region Test UpdateKhachHang
        [Test]
        public void UpdateKhachHang_TenKhachHangRong_ReturnsError()
        {
            var kh = new KhachHangDTO
            {
                TenKhachHang = "",
                SoDienThoai = "0123456789",
                DiaChi = "Hanoi"
            };

            var result = bll.UpdateKhachHang(kh);

            Assert.That(result, Is.EqualTo("Họ và tên khách hàng không được bỏ trống!"));
        }

        [Test]
        public void UpdateKhachHang_SoDienThoaiSaiDoDai_ReturnsError()
        {
            var kh = new KhachHangDTO
            {
                TenKhachHang = "Nguyen Van A",
                SoDienThoai = "01234",
                DiaChi = "Hanoi"
            };

            var result = bll.UpdateKhachHang(kh);

            Assert.That(result, Is.EqualTo("Số điện thoại phải 10 số!"));
        }

        [Test]
        public void UpdateKhachHang_DiaChiRong_ReturnsError()
        {
            var kh = new KhachHangDTO
            {
                TenKhachHang = "Nguyen Van A",
                SoDienThoai = "0123456789",
                DiaChi = ""
            };

            var result = bll.UpdateKhachHang(kh);

            Assert.That(result, Is.EqualTo("Vui lòng nhập địa chỉ của khách hàng!"));
        }
        #endregion
    }
}
