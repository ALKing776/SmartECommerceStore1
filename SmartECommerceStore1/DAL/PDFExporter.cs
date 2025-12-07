using System.IO;
using System.Collections.Generic;
using iTextSharp.text;
using iTextSharp.text.pdf;
using SmartECommerceStore1.Model;
namespace SmartECommerceStore1.DAL
{
   
        public static class PDFExporter
        {
            public static string DefaultInvoicesFolder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "GoMart_Invoices");

            public static string ExportBillToPDF(Bill bill, string folderPath = null)
            {
                try
                {
                    folderPath = folderPath ?? DefaultInvoicesFolder;

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string fileName = $"{bill.Bill_ID}_{DateTime.Now:HHmmss}.pdf";
                    string fullPath = Path.Combine(folderPath, fileName);

                    using (FileStream fs = new FileStream(fullPath, FileMode.Create))
                    {
                        Document document = new Document(PageSize.A4, 50, 50, 50, 50);
                        PdfWriter writer = PdfWriter.GetInstance(document, fs);

                        document.Open();
                        WriteBillContent(document, bill);
                        document.Close();
                    }

                    return fullPath;
                }
                catch (Exception ex)
                {
                    throw new Exception($"PDF Export Error: {ex.Message}");
                }
            }

            private static void WriteBillContent(Document document, Bill bill)
            {
                // استخدام أسماء متغيرة مختلفة لتجنب التعارض
                var pdfTitleFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 18, iTextSharp.text.Font.BOLD);
                var pdfHeaderFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12, iTextSharp.text.Font.BOLD);
                var pdfNormalFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 10, iTextSharp.text.Font.NORMAL);
                var pdfSmallFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.NORMAL);

                // العنوان
                Paragraph title = new Paragraph("Sales Invoice", pdfTitleFont);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 20f;
                document.Add(title);

                // معلومات الفاتورة
                PdfPTable infoTable = new PdfPTable(2);
                infoTable.WidthPercentage = 100;
                infoTable.SetWidths(new float[] { 1, 1 });

                // معلومات المتجر
                PdfPCell storeCell = new PdfPCell(new Phrase("GoMart Store\nPhone: 0123456789\nEmail: info@gomart.com\nDate: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"), pdfNormalFont));
                storeCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                infoTable.AddCell(storeCell);

                // معلومات الفاتورة
                string billInfo = $"Invoice No: {bill.Bill_ID}\nDate: {bill.SellDate:yyyy-MM-dd HH:mm}\nSeller: {bill.SellerName}\n";

                if (!string.IsNullOrEmpty(bill.CustomerName))
                    billInfo += $"Customer: {bill.CustomerName}\n";

                if (!string.IsNullOrEmpty(bill.CustomerPhone))
                    billInfo += $"Phone: {bill.CustomerPhone}";

                PdfPCell billCell = new PdfPCell(new Phrase(billInfo, pdfNormalFont));
                billCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                billCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                infoTable.AddCell(billCell);

                document.Add(infoTable);
                document.Add(Chunk.NEWLINE);

                // جدول المنتجات
                PdfPTable productsTable = new PdfPTable(5);
                productsTable.WidthPercentage = 100;
                productsTable.SetWidths(new float[] { 3, 1, 2, 2, 2 });

                // العناوين
                productsTable.AddCell(new PdfPCell(new Phrase("Product", pdfHeaderFont)) { BackgroundColor = new BaseColor(220, 220, 220) });
                productsTable.AddCell(new PdfPCell(new Phrase("Qty", pdfHeaderFont)) { BackgroundColor = new BaseColor(220, 220, 220) });
                productsTable.AddCell(new PdfPCell(new Phrase("Price", pdfHeaderFont)) { BackgroundColor = new BaseColor(220, 220, 220) });
                productsTable.AddCell(new PdfPCell(new Phrase("Discount", pdfHeaderFont)) { BackgroundColor = new BaseColor(220, 220, 220) });
                productsTable.AddCell(new PdfPCell(new Phrase("Total", pdfHeaderFont)) { BackgroundColor = new BaseColor(220, 220, 220) });

                // البيانات
                decimal subTotal = 0;
                foreach (var detail in bill.BillDetails)
                {
                    productsTable.AddCell(new PdfPCell(new Phrase(detail.ProductName, pdfNormalFont)));
                    productsTable.AddCell(new PdfPCell(new Phrase(detail.Quantity.ToString(), pdfNormalFont)));
                    productsTable.AddCell(new PdfPCell(new Phrase(detail.UnitPrice.ToString("C"), pdfNormalFont)));
                    productsTable.AddCell(new PdfPCell(new Phrase(detail.Discount.ToString("C"), pdfNormalFont)));
                    productsTable.AddCell(new PdfPCell(new Phrase(detail.TotalPrice.ToString("C"), pdfNormalFont)));
                    subTotal += detail.TotalPrice;
                }

                document.Add(productsTable);
                document.Add(Chunk.NEWLINE);

                // الإجماليات
                PdfPTable totalsTable = new PdfPTable(2);
                totalsTable.WidthPercentage = 50;
                totalsTable.SetWidths(new float[] { 2, 3 });

                AddSummaryRow(totalsTable, "Sub Total:", subTotal.ToString("C"), pdfHeaderFont, pdfNormalFont);
                AddSummaryRow(totalsTable, "Discount:", bill.Discount.ToString("C"), pdfHeaderFont, pdfNormalFont);
                AddSummaryRow(totalsTable, "Net Amount:", bill.NetAmount.ToString("C"), pdfHeaderFont, pdfHeaderFont);
                AddSummaryRow(totalsTable, "Payment Method:", bill.PaymentMethod, pdfHeaderFont, pdfNormalFont);

                document.Add(totalsTable);
                document.Add(Chunk.NEWLINE);

                // التذييل
                Paragraph footer = new Paragraph("Thank you for shopping at GoMart!\nSupport: 8001234567", pdfSmallFont);
                footer.Alignment = Element.ALIGN_CENTER;
                footer.SpacingBefore = 20f;
                document.Add(footer);
            }

            private static void AddSummaryRow(PdfPTable table, string label, string value, iTextSharp.text.Font labelFont, iTextSharp.text.Font valueFont)
            {
                table.AddCell(new PdfPCell(new Phrase(label, labelFont)) { Border = iTextSharp.text.Rectangle.NO_BORDER });
                table.AddCell(new PdfPCell(new Phrase(value, valueFont)) { Border = iTextSharp.text.Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT });
            }
        }
    }