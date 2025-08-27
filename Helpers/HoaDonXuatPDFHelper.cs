using System;
using System.Data;
using System.IO;
using DTO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Collections.Generic;
namespace Helpers
{
    public class HoaDonXuatPDFHelper
    {
        public static void XuatPDF(string filePath, PhieuXuatHangDTO pxh, DataTable chiTietPhieu, string tenKhachHang, string diaChi, string soDienThoai, string tenCongTy = "GIA TIEN SPORT")
        {
            Document doc = new Document(PageSize.A4, 30, 30, 30, 30);
            PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
            doc.Open();

            // Sử dụng font unicode từ hệ thống
            string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
            BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

            var fontTieuDe = new Font(baseFont, 14, Font.BOLD);
            var fontNormal = new Font(baseFont, 11, Font.NORMAL);
            var fontBold = new Font(baseFont, 11, Font.BOLD);

            // Tiêu đề
            Paragraph tenCT = new Paragraph(tenCongTy.ToUpper(), fontTieuDe);
            tenCT.Alignment = Element.ALIGN_CENTER;
            doc.Add(tenCT);

            Paragraph tieuDe = new Paragraph("PHIẾU XUẤT KHO BÁN HÀNG", fontTieuDe);
            tieuDe.Alignment = Element.ALIGN_CENTER;
            doc.Add(tieuDe);

            Paragraph ngayLap = new Paragraph("Ngày " + pxh.NgayTao.ToString("dd 'tháng' MM 'năm' yyyy"), fontNormal);
            ngayLap.Alignment = Element.ALIGN_CENTER;
            doc.Add(ngayLap);
            doc.Add(new Paragraph(" ", fontNormal));

            // Thông tin khách hàng
            doc.Add(new Paragraph("Mã phiếu: " + pxh.MaPhieu, fontNormal));
            doc.Add(new Paragraph("Tên khách hàng: " + tenKhachHang, fontNormal));
            doc.Add(new Paragraph("Địa chỉ: " + diaChi, fontNormal));
            doc.Add(new Paragraph("Điện thoại: " + soDienThoai, fontNormal));
            doc.Add(new Paragraph(" ", fontNormal));

            // Bảng chi tiết
            PdfPTable table = new PdfPTable(7);
            table.WidthPercentage = 100;
            table.SetWidths(new float[] { 6, 12, 28, 10, 10, 14, 18 });

            int tongSoLuong = 0;
            string[] headers = { "STT", "Mã hàng", "Tên hàng", "Size", "Số lượng", "Đơn giá", "Thành tiền" };
            foreach (var header in headers)
            {
                table.AddCell(new PdfPCell(new Phrase(header, fontBold)) { HorizontalAlignment = Element.ALIGN_CENTER });
            }

            decimal tongTien = 0;
            int stt = 1;
            foreach (DataRow row in chiTietPhieu.Rows)
            {
                decimal donGia = Convert.ToDecimal(row["GiaXuat"]);
                int soLuong = Convert.ToInt32(row["SoLuong"]);
                decimal thanhTien = donGia * soLuong;
                tongSoLuong += soLuong;

                table.AddCell(new PdfPCell(new Phrase(stt++.ToString(), fontNormal)));
                table.AddCell(new PdfPCell(new Phrase(row["MaSanPham"].ToString(), fontNormal)));
                table.AddCell(new PdfPCell(new Phrase(row["TenSanPham"].ToString(), fontNormal)));
                table.AddCell(new PdfPCell(new Phrase(row["Size"].ToString(), fontNormal)));
                table.AddCell(new PdfPCell(new Phrase(soLuong.ToString(), fontNormal)) { HorizontalAlignment = Element.ALIGN_RIGHT });
                table.AddCell(new PdfPCell(new Phrase(donGia.ToString("N0"), fontNormal)) { HorizontalAlignment = Element.ALIGN_RIGHT });
                table.AddCell(new PdfPCell(new Phrase(thanhTien.ToString("N0"), fontNormal)) { HorizontalAlignment = Element.ALIGN_RIGHT });

                tongTien += thanhTien;
            }

            // ===== DÒNG TỔNG CUỐI BẢNG =====
            PdfPCell cellCong = new PdfPCell(new Phrase("Tổng cộng:", fontBold));
            cellCong.Colspan = 4; // Gộp 4 ô đầu
            cellCong.HorizontalAlignment = Element.ALIGN_CENTER;
            table.AddCell(cellCong);

            // Tổng số lượng
            PdfPCell cellTongSL = new PdfPCell(new Phrase(tongSoLuong.ToString(), fontBold));
            cellTongSL.HorizontalAlignment = Element.ALIGN_RIGHT;
            table.AddCell(cellTongSL);

            // Ô Đơn giá để trống
            table.AddCell(new PdfPCell(new Phrase("", fontBold)));

            // Tổng thành tiền
            PdfPCell cellTongTien = new PdfPCell(new Phrase(tongTien.ToString("N0"), fontBold));
            cellTongTien.HorizontalAlignment = Element.ALIGN_RIGHT;
            table.AddCell(cellTongTien);

            doc.Add(table);

            // Tổng tiền
            //doc.Add(new Paragraph("", fontNormal));
            //doc.Add(new Paragraph("Thuế GTGT: 0 đ", fontNormal));
            doc.Add(new Paragraph("Tổng tiền hàng: " + tongTien.ToString("N0") + " đ", fontBold));
            doc.Add(new Paragraph("Số tiền viết bằng chữ: " + ChuyenSoSangChu(tongTien), fontNormal));

            doc.Add(new Paragraph(" ", fontNormal));

            // Tạo bảng có 4 cột cho phần ký tên
            PdfPTable tableKyTen = new PdfPTable(3);
            tableKyTen.WidthPercentage = 120;
            tableKyTen.SetWidths(new float[] { 40, 40, 40 });

            // Dòng 1: tiêu đề các bên
            tableKyTen.AddCell(new PdfPCell(new Phrase("Người nhận hàng", fontNormal)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
            tableKyTen.AddCell(new PdfPCell(new Phrase("Người lập phiếu", fontNormal)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });
            tableKyTen.AddCell(new PdfPCell(new Phrase("Quản lý kho", fontNormal)) { Border = 0, HorizontalAlignment = Element.ALIGN_CENTER });

            // Dòng 2: chỗ ký tên
            tableKyTen.AddCell(new PdfPCell(new Phrase("(Ký, họ tên)", fontNormal)) { Border = 0, PaddingTop = 2f, HorizontalAlignment = Element.ALIGN_CENTER });
            tableKyTen.AddCell(new PdfPCell(new Phrase("(Ký, họ tên)", fontNormal)) { Border = 0, PaddingTop = 2f, HorizontalAlignment = Element.ALIGN_CENTER });
            tableKyTen.AddCell(new PdfPCell(new Phrase("(Ký, họ tên)", fontNormal)) { Border = 0, PaddingTop = 2f, HorizontalAlignment = Element.ALIGN_CENTER });

            // Thêm bảng vào tài liệu
            doc.Add(tableKyTen);

            doc.Close();
        }

        // Chuyển số thành chữ (rút gọn, bạn có thể dùng thư viện nếu muốn hỗ trợ tốt hơn)
        public static string ChuyenSoSangChu(decimal number)
        {
            if (number == 0) return "Không đồng";

            string[] dv = { "", "nghìn", "triệu", "tỷ" };
            string[] cs = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };

            string s = ((long)number).ToString();
            string result = "";

            int len = s.Length;
            int groupCount = 0;

            while (len > 0)
            {
                int start = Math.Max(0, len - 3);
                string group = s.Substring(start, len - start);
                int num = int.Parse(group);

                string groupText = DocGroup(num, groupCount == 0, cs);
                if (groupText != "")
                {
                    result = groupText + " " + dv[groupCount] + " " + result;
                }

                len = start;
                groupCount++;
            }

            result = result.Trim();
            result = char.ToUpper(result[0]) + result.Substring(1);
            return result + " đồng";
        }

        private static string DocGroup(int num, bool isLastGroup, string[] cs)
        {
            int tram = num / 100;
            int chuc = (num % 100) / 10;
            int donvi = num % 10;
            string result = "";

            if (tram > 0)
            {
                result += cs[tram] + " trăm";
            }

            if (chuc > 1)
            {
                result += (tram > 0 ? " " : "") + cs[chuc] + " mươi";
                if (donvi == 1)
                    result += " mốt";
                else if (donvi == 5)
                    result += " lăm";
                else if (donvi > 0)
                    result += " " + cs[donvi];
            }
            else if (chuc == 1)
            {
                result += (tram > 0 ? " " : "") + "mười";
                if (donvi == 5)
                    result += " lăm";
                else if (donvi > 0)
                    result += " " + cs[donvi];
            }
            else if (chuc == 0 && donvi > 0)
            {
                result += (tram > 0 ? " lẻ" : "") + " " + cs[donvi];
            }

            return result.Trim();
        }
    }
}
