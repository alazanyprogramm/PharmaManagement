    using PharmaManagement.Data;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Security.Cryptography;
    using System.Text;
    using System.Threading.Tasks;
using PharmaManagement.Data.Models;
//using PharmaManagement.Data;
 //sing PharmaManagement.Data.Models;

namespace PharmaManagement.Data.Repositeries
{



        public class BatchRepository
        { 
            public DataTable GetAll() => DbHelper.ExecuteSelectCommand("SELECT * FROM Batches");

        public void Add(Batch batch)
        {
            string query = @"INSERT INTO Batches (ProductId, BatchNumber, WarehouseId, 
          Quantity, ExpiryDate, ReceivedDate,CreatedAt)
          VALUES (@ProductId, @BatchNumber, @WarehouseId,@Quantity, 
           @ExpiryDate, @ReceivedDate, @CreatedAt)";
            SqlParameter[] parameters = {
                new SqlParameter("@ProductId", batch.ProductId),
                new SqlParameter("@BatchNumber", batch.BatchNumber),
                new SqlParameter("@WarehouseId", batch.WarehouseId),//
                new SqlParameter("@Quantity", batch.Quantity),
                new SqlParameter("@ExpiryDate", batch.ExpiryDate),
                new SqlParameter("@ReceivedDate", batch.ReceivedDate),//(object)DBNull.Value),
                new SqlParameter("@CreatedAt", batch.CreatedAt) };
            DbHelper.ExecuteNonQuery(query, parameters);
        }

        public void Update(Batch batch)
        {
            string query = @"UPDATE Batches SET ProductId=@ProductId, 
    BatchNumber=@BatchNumber, WarehouseId=@WarehouseId,Quantity=@Quantity,ExpiryDate=@ExpiryDate, 
    ReceivedDate=@ReceivedDate WHERE BatchId=@BatchId";
            SqlParameter[] parameters = {
                new SqlParameter("@ProductId", batch.ProductId),
                new SqlParameter("@BatchNumber", batch.BatchNumber),
                new SqlParameter("@WarehouseId", batch.WarehouseId),//object)DBNull.Value),
                new SqlParameter("@Quantity", batch.Quantity),
                new SqlParameter("@ExpiryDate", batch.ExpiryDate),
                new SqlParameter("@ReceivedDate", batch.ReceivedDate),//bject)DBNull.Value),
                new SqlParameter("@BatchId", batch.BatchId)};
            DbHelper.ExecuteNonQuery(query, parameters);
        }
        public void Delete(int batchId)
        {
            string query = "DELETE FROM Batches WHERE BatchId=@BatchId";
                SqlParameter[] parameters = {
                new SqlParameter("@BatchId", batchId) };
            DbHelper.ExecuteNonQuery(query, parameters);
        }
    }
}
          