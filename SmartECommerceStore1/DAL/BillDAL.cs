using SmartECommerceStore1.Data;
using SmartECommerceStore1.Model;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartECommerceStore1.DAL
{
    public class BillDAL
    {
      
 
            private readonly DatabaseContext _dbContext;

            public BillDAL()
            {
                _dbContext = new DatabaseContext();
            }

            // إنشاء فاتورة جديدة مع تفاصيلها
            public string CreateBill(Bill bill)
            {
                SqlTransaction transaction = null;

                try
                {
                    using (SqlConnection con = _dbContext.GetConnection())
                    {
                        con.Open();
                        transaction = con.BeginTransaction();

                        // 1. إنشاء الفاتورة الرئيسية
                        string billQuery = @"
                        INSERT INTO tblBill 
                        (Bill_ID, SellerID, CustomerName, CustomerPhone, 
                         TotalAmount, Discount, NetAmount, PaymentMethod, PaymentStatus, Notes)
                        VALUES (@BillID, @SellerID, @CustomerName, @CustomerPhone, 
                                @TotalAmount, @Discount, @NetAmount, @PaymentMethod, @PaymentStatus, @Notes)";

                        SqlCommand billCmd = new SqlCommand(billQuery, con, transaction);
                        billCmd.Parameters.AddWithValue("@BillID", bill.Bill_ID);
                        billCmd.Parameters.AddWithValue("@SellerID", bill.SellerID);
                        billCmd.Parameters.AddWithValue("@CustomerName",
                            string.IsNullOrEmpty(bill.CustomerName) ? (object)DBNull.Value : bill.CustomerName);
                        billCmd.Parameters.AddWithValue("@CustomerPhone",
                            string.IsNullOrEmpty(bill.CustomerPhone) ? (object)DBNull.Value : bill.CustomerPhone);
                        billCmd.Parameters.AddWithValue("@TotalAmount", bill.TotalAmount);
                        billCmd.Parameters.AddWithValue("@Discount", bill.Discount);
                        billCmd.Parameters.AddWithValue("@NetAmount", bill.NetAmount);
                        billCmd.Parameters.AddWithValue("@PaymentMethod",
                            string.IsNullOrEmpty(bill.PaymentMethod) ? (object)DBNull.Value : bill.PaymentMethod);
                        billCmd.Parameters.AddWithValue("@PaymentStatus",
                            string.IsNullOrEmpty(bill.PaymentStatus) ? "Paid" : bill.PaymentStatus);
                        billCmd.Parameters.AddWithValue("@Notes",
                            string.IsNullOrEmpty(bill.Notes) ? (object)DBNull.Value : bill.Notes);

                        billCmd.ExecuteNonQuery();

                        // 2. إضافة تفاصيل الفاتورة وتحديث المخزون
                        foreach (var detail in bill.BillDetails)
                        {
                            // إضافة تفصيل الفاتورة
                            string detailQuery = @"
                            INSERT INTO tblBillDetails 
                            (Bill_ID, ProdID, Quantity, UnitPrice, TotalPrice, Discount)
                            VALUES (@BillID, @ProductID, @Quantity, @UnitPrice, @TotalPrice, @DetailDiscount)";

                            SqlCommand detailCmd = new SqlCommand(detailQuery, con, transaction);
                            detailCmd.Parameters.AddWithValue("@BillID", bill.Bill_ID);
                            detailCmd.Parameters.AddWithValue("@ProductID", detail.ProdID);
                            detailCmd.Parameters.AddWithValue("@Quantity", detail.Quantity);
                            detailCmd.Parameters.AddWithValue("@UnitPrice", detail.UnitPrice);
                            detailCmd.Parameters.AddWithValue("@TotalPrice", detail.TotalPrice);
                            detailCmd.Parameters.AddWithValue("@DetailDiscount", detail.Discount);
                            detailCmd.ExecuteNonQuery();

                            // تحديث كمية المنتج في المخزون
                            string updateQuery = @"
                            UPDATE tblProduct 
                            SET ProdQty = ProdQty - @SoldQuantity 
                            WHERE ProdID = @ProductID AND ProdQty >= @SoldQuantity";

                            SqlCommand updateCmd = new SqlCommand(updateQuery, con, transaction);
                            updateCmd.Parameters.AddWithValue("@ProductID", detail.ProdID);
                            updateCmd.Parameters.AddWithValue("@SoldQuantity", detail.Quantity);
                            updateCmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return bill.Bill_ID;
                    }
                }
                catch (Exception ex)
                {
                    transaction?.Rollback();
                    throw new Exception($"خطأ في إنشاء الفاتورة: {ex.Message}");
                }
            }

            // الحصول على جميع الفواتير
            public List<Bill> GetAllBills()
            {
                List<Bill> bills = new List<Bill>();

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT b.Bill_ID, b.SellerID, s.FullName as SellerName, 
                           b.SellDate, b.CustomerName, b.CustomerPhone, 
                           b.TotalAmount, b.Discount, b.NetAmount, 
                           b.PaymentMethod, b.PaymentStatus, b.Notes
                    FROM tblBill b
                    LEFT JOIN tblSeller s ON b.SellerID = s.SellerID
                    ORDER BY b.SellDate DESC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            Bill bill = new Bill
                            {
                                Bill_ID = reader["Bill_ID"].ToString(),
                                SellerID = Convert.ToInt32(reader["SellerID"]),
                                SellerName = reader["SellerName"] != DBNull.Value ?
                                             reader["SellerName"].ToString() : string.Empty,
                                SellDate = Convert.ToDateTime(reader["SellDate"]),
                                CustomerName = reader["CustomerName"] != DBNull.Value ?
                                              reader["CustomerName"].ToString() : string.Empty,
                                CustomerPhone = reader["CustomerPhone"] != DBNull.Value ?
                                               reader["CustomerPhone"].ToString() : string.Empty,
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                Discount = Convert.ToDecimal(reader["Discount"]),
                                NetAmount = Convert.ToDecimal(reader["NetAmount"]),
                                PaymentMethod = reader["PaymentMethod"] != DBNull.Value ?
                                               reader["PaymentMethod"].ToString() : string.Empty,
                                PaymentStatus = reader["PaymentStatus"] != DBNull.Value ?
                                               reader["PaymentStatus"].ToString() : "Paid",
                                Notes = reader["Notes"] != DBNull.Value ?
                                       reader["Notes"].ToString() : string.Empty
                            };
                            bills.Add(bill);
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في جلب الفواتير: {ex.Message}");
                    }
                }

                return bills;
            }

            // الحصول على تفاصيل فاتورة
            public List<BillDetail> GetBillDetails(string billId)
            {
                List<BillDetail> details = new List<BillDetail>();

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT bd.BillDetailID, bd.Bill_ID, bd.ProdID, p.ProdName, 
                           bd.Quantity, bd.UnitPrice, bd.TotalPrice, bd.Discount
                    FROM tblBillDetails bd
                    INNER JOIN tblProduct p ON bd.ProdID = p.ProdID
                    WHERE bd.Bill_ID = @BillID";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@BillID", billId);

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            BillDetail detail = new BillDetail
                            {
                                BillDetailID = Convert.ToInt32(reader["BillDetailID"]),
                                Bill_ID = reader["Bill_ID"].ToString(),
                                ProdID = Convert.ToInt32(reader["ProdID"]),
                                ProductName = reader["ProdName"].ToString(),
                                Quantity = Convert.ToInt32(reader["Quantity"]),
                                UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                                TotalPrice = Convert.ToDecimal(reader["TotalPrice"]),
                                Discount = Convert.ToDecimal(reader["Discount"])
                            };
                            details.Add(detail);
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في جلب تفاصيل الفاتورة: {ex.Message}");
                    }
                }

                return details;
            }

            // الحصول على فاتورة كاملة مع تفاصيلها
            public Bill GetBillWithDetails(string billId)
            {
                Bill bill = null;

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT b.Bill_ID, b.SellerID, s.FullName as SellerName, 
                           b.SellDate, b.CustomerName, b.CustomerPhone, 
                           b.TotalAmount, b.Discount, b.NetAmount, 
                           b.PaymentMethod, b.PaymentStatus, b.Notes
                    FROM tblBill b
                    LEFT JOIN tblSeller s ON b.SellerID = s.SellerID
                    WHERE b.Bill_ID = @BillID";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@BillID", billId);

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            bill = new Bill
                            {
                                Bill_ID = reader["Bill_ID"].ToString(),
                                SellerID = Convert.ToInt32(reader["SellerID"]),
                                SellerName = reader["SellerName"] != DBNull.Value ?
                                             reader["SellerName"].ToString() : string.Empty,
                                SellDate = Convert.ToDateTime(reader["SellDate"]),
                                CustomerName = reader["CustomerName"] != DBNull.Value ?
                                              reader["CustomerName"].ToString() : string.Empty,
                                CustomerPhone = reader["CustomerPhone"] != DBNull.Value ?
                                               reader["CustomerPhone"].ToString() : string.Empty,
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                Discount = Convert.ToDecimal(reader["Discount"]),
                                NetAmount = Convert.ToDecimal(reader["NetAmount"]),
                                PaymentMethod = reader["PaymentMethod"] != DBNull.Value ?
                                               reader["PaymentMethod"].ToString() : string.Empty,
                                PaymentStatus = reader["PaymentStatus"] != DBNull.Value ?
                                               reader["PaymentStatus"].ToString() : "Paid",
                                Notes = reader["Notes"] != DBNull.Value ?
                                       reader["Notes"].ToString() : string.Empty
                            };

                            reader.Close();

                            // جلب تفاصيل الفاتورة
                            bill.BillDetails = GetBillDetails(billId);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في جلب الفاتورة: {ex.Message}");
                    }
                }

                return bill;
            }

            // توليد رقم فاتورة جديد
            public string GenerateBillNumber()
            {
                string prefix = "INV";
                string datePart = DateTime.Now.ToString("yyyyMMdd");

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT COUNT(*) 
                    FROM tblBill 
                    WHERE Bill_ID LIKE @Pattern";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Pattern", $"{prefix}{datePart}%");

                    try
                    {
                        con.Open();
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return $"{prefix}{datePart}{(count + 1):000}";
                    }
                    catch (Exception ex)
                    {
                        // إذا حدث خطأ، نعود لرقم افتراضي
                        return $"{prefix}{datePart}001";
                    }
                }
            }

            // الحصول على إحصائيات المبيعات
            public SalesStatistics GetSalesStatistics(DateTime fromDate, DateTime toDate)
            {
                var statistics = new SalesStatistics();

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT 
                        COUNT(*) as TotalBills,
                        SUM(NetAmount) as TotalSales,
                        SUM(Discount) as TotalDiscount,
                        AVG(NetAmount) as AverageBill
                    FROM tblBill 
                    WHERE SellDate BETWEEN @FromDate AND @ToDate";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@FromDate", fromDate);
                    cmd.Parameters.AddWithValue("@ToDate", toDate);

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            statistics.TotalBills = reader["TotalBills"] != DBNull.Value ?
                                                   Convert.ToInt32(reader["TotalBills"]) : 0;
                            statistics.TotalSales = reader["TotalSales"] != DBNull.Value ?
                                                   Convert.ToDecimal(reader["TotalSales"]) : 0;
                            statistics.TotalDiscount = reader["TotalDiscount"] != DBNull.Value ?
                                                      Convert.ToDecimal(reader["TotalDiscount"]) : 0;
                            statistics.AverageBill = reader["AverageBill"] != DBNull.Value ?
                                                    Convert.ToDecimal(reader["AverageBill"]) : 0;
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في جلب إحصائيات المبيعات: {ex.Message}");
                    }
                }

                return statistics;
            }

            // الحصول على المبيعات اليومية
            public List<DailySales> GetDailySales(DateTime date)
            {
                List<DailySales> dailySales = new List<DailySales>();

                using (SqlConnection con = _dbContext.GetConnection())
                {
                    string query = @"
                    SELECT 
                        CONVERT(DATE, SellDate) as SaleDate,
                        COUNT(*) as BillCount,
                        SUM(NetAmount) as TotalAmount
                    FROM tblBill 
                    WHERE CONVERT(DATE, SellDate) = @SaleDate
                    GROUP BY CONVERT(DATE, SellDate)
                    ORDER BY SaleDate";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@SaleDate", date.Date);

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            DailySales sales = new DailySales
                            {
                                SaleDate = Convert.ToDateTime(reader["SaleDate"]),
                                BillCount = Convert.ToInt32(reader["BillCount"]),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"])
                            };
                            dailySales.Add(sales);
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"خطأ في جلب المبيعات اليومية: {ex.Message}");
                    }
                }

                return dailySales;
            }
        }

        // كلاس للإحصائيات
        public class SalesStatistics
        {
            public int TotalBills { get; set; }
            public decimal TotalSales { get; set; }
            public decimal TotalDiscount { get; set; }
            public decimal AverageBill { get; set; }
        }

        // كلاس للمبيعات اليومية
        public class DailySales
        {
            public DateTime SaleDate { get; set; }
            public int BillCount { get; set; }
            public decimal TotalAmount { get; set; }
        }
    }