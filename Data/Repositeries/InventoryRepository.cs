using PharmaManagement.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PharmaManagement.Data.Models;

namespace PharmaManagement.Data.Repositeries
{
    public class InventoryRepository
    {
         
    
        public DataTable GetAllTransactions() => DbHelper.ExecuteSelectCommand("SELECT * FROM InventoryTransactions");

        public void AddTransaction(InventoryTransaction transaction)
        {
            string query = @"INSERT INTO InventoryTransactions(ProductId, BatchId, WarehouseId, TransactionType, ReferenceType, 
    ReferenceId, QuantityDelta, BalanceAfter, TransactionDate, CreatedBy,Note)
       VALUES(@ProductId, @BatchId, @WarehouseId, @TransactionType, 
    @ReferenceType, @ReferenceId, @QuantityDelta, @BalanceAfter, @TransactionDate, 
    @CreatedBy, @Note)";

            SqlParameter[] parameters ={
                new SqlParameter("@ProductId", transaction.ProductId),
                new SqlParameter("@BatchId", transaction.BatchId),//(object)DBNull.Value),
                new SqlParameter("@WarehouseId", transaction.WarehouseId ),//?? (object)DBNull.Value),
                new SqlParameter("@TransactionType", transaction.TransactionType),
                new SqlParameter("@ReferenceType", transaction.ReferenceType),//object)DBNull.Value),
                new SqlParameter("@ReferenceId", transaction.ReferenceId),//object)DBNull.Value),
                new SqlParameter("@QuantityDelta", transaction.QuantityDelta),
                new SqlParameter("@BalanceAfter", transaction.BalanceAfter), //?? (object)DBNull.Value),
                new SqlParameter("@TransactionDate", transaction.TransactionDate),
                new SqlParameter("@CreatedBy", transaction.CreatedBy),// ?? (object)DBNull.Value),
                new SqlParameter("@Note", transaction.Note) };//ect)DBNull.Value)};
            DbHelper.ExecuteNonQuery(query, parameters);
        }
     }
 }
