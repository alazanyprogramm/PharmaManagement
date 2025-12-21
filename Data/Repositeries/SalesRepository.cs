using PharmaManagement.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using PharmaManagement.Data.Models;
using System.Windows.Forms;

namespace PharmaManagement.Data.Repositeries
{
    public class SalesRepository
    {
         
    
        public DataTable GetAll() => DbHelper.ExecuteSelectCommand("SELECT * FROM Sales");

    //public  Add(Sale sale,DataTable item)
    public void Add(Sale sale,DataTable item)
        {

            string query = @"INSERT INTO Sales (CustomerId,InvoiceNumber,SaleDate,TotalAmount,PaymentMethod,Notes,CreatedBy,CreatedAt,Status)
                             VALUES (@CustomerId,@InvoiceNumber,@SaleDate,@TotalAmount,@PaymentMethod,@Notes,@CreatedBy,@CreatedAt,@Status)";
            string querysaleItem = @"INSERT INTO SaleItems(SaleId,ProductId,Quantity,UnitPrice,Total)
                             VALUES(@SaleId,@ProductId,@Quantity,@UnitPrice,@Total)";
            SqlParameter[] parameters = {
                new SqlParameter("@CustomerId", sale.CustomerId),//object)DBNull.Value),
                new SqlParameter("@InvoiceNumber", sale.InvoiceNumber),
                new SqlParameter("@SaleDate", sale.SaleDate),
                new SqlParameter("@TotalAmount", sale.TotalAmount),
                new SqlParameter("@PaymentMethod", sale.PaymentMethod),//object)DBNull.Value),
                new SqlParameter("@Notes", sale.Notes),//bject)DBNull.Value),
                new SqlParameter("@CreatedBy", sale.CreatedBy),//object)DBNull.Value),
                new SqlParameter("@CreatedAt", sale.CreatedAt),
                new SqlParameter("@Status", sale.Status)};
            DbHelper.ExecuteNonQuery(query, parameters);


            foreach (DataRow row in item.Rows) 
            {
                int ProductId = Convert.ToInt32(row["ProductId"]);
                decimal qty = Convert.ToDecimal(row["Qty"]);
                decimal unitprice = Convert.ToDecimal(row["UnitPrice"]);
                decimal total = Convert.ToDecimal(row["Total"]);
                SqlParameter[] parameters2 = {
                    new SqlParameter("@saleId", sale.SaleId),
                    new SqlParameter("@ProductId", ProductId),
                    new SqlParameter("@Quantity", qty),
                    new SqlParameter("@UnitPrice", unitprice),
                    new SqlParameter("@Total", total)
                };
                DbHelper.ExecuteNonQuery(querysaleItem, parameters2);
            }


                //return (int)DbHelper.ExecuteScalar(querysaleItem, parameters2);

            
        }
            
        public void UpdateStatus(int saleId, string status)
        { 
            string query = "UPDATE Sales SET Status=@Status WHERE SaleId=@SaleId";
            SqlParameter[] parameters = {
                new SqlParameter("@Status", status),
                new SqlParameter("@SaleId", saleId)};
            DbHelper.ExecuteNonQuery(query, parameters);
        }
    }
}

            