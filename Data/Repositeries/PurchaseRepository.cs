using PharmaManagement.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using PharmaManagement.Data.Models;

namespace PharmaManagement.Data.Repositeries
{
    public class PurchaseRepository
    {
        public DataTable GetAll() => DbHelper.ExecuteSelectCommand("SELECT * FROM Purchases");

        public void Add(Purchase purchase)
        {

            string query = @"INSERT INTO Purchases (SupplierId,InvoiceNumber, 
PurchaseDate, TotalAmount, Notes, CreatedBy,CreatedAt,Status)
                             VALUES (@SupplierId,@InvoiceNumber,@PurchaseDate, 
@TotalAmount, @Notes, @CreatedBy, @CreatedAt, @Status)";
            SqlParameter[] parameters ={
    new SqlParameter("@SupplierId", purchase.SupplierId),
                new SqlParameter("@InvoiceNumber", purchase.InvoiceNumber),
                new SqlParameter("@PurchaseDate", purchase.PurchaseDate),
                new SqlParameter("@TotalAmount", purchase.TotalAmount),
                new SqlParameter("@Notes", purchase.Notes),//(object) DBNull.Value),
                new SqlParameter("@CreatedBy", purchase.CreatedBy),// object) DBNull.Value),
                new SqlParameter("@CreatedAt", purchase.CreatedAt),
                new SqlParameter("@Status", purchase.Status)};
            DbHelper.ExecuteNonQuery(query, parameters);
        }

        public void UpdateStatus(int purchaseId, string status)
        {
            string query = "UPDATE Purchases SET Status=@Status WHERE PurchaseId = @PurchaseId";
            SqlParameter[] parameters = {
                new SqlParameter("@Status", status),
                new SqlParameter("@PurchaseId",purchaseId)};
            DbHelper.ExecuteNonQuery(query, parameters);
        }
    }
            
}
