using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASM01_XUnit
{
    public class TaiKhoanBLLTest
    {
        #region khởi tạo (Constructor)

        private readonly TaiKhoanBLL _taiKhoanBLL;
        public TaiKhoanBLLTest()
        {
            _taiKhoanBLL = new TaiKhoanBLL();
        }

        #endregion

        #region Method KiemTraDangNhap
        [Fact]
        public void KiemTraDangNhap_EmptyEmail_ReturnsError()
        {
            var result = _taiKhoanBLL.KiemTraDangNhap("", "123456");
            Assert.Equal("Vui lòng nhập emai!l", result);
        }        

        #endregion

    }
}
