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
using Microsoft.SqlServer.Server;

namespace PharmaManagement.Data.Repositeries
{
    public class ProductRepository
    {


        public DataTable GetAll() => DbHelper.ExecuteSelectCommand("SELECT * FROM Products");

        public void Add(Product product) {

            string query =@"INSERT INTO Products (Code,Name,GenericName,UnitCost,SellingPrice,ReorderLevel,IsActive,CreatedAt)
                              VALUES (@Code,@Name,@GenericName,@UnitCost,@SellingPrice,@ReorderLevel,@IsActive,@CreatedAt)";
            //"INSERT INTO Pro cts (Code,Name,GenericName,UnitCost,SellingPrice,ReorderLevel,IsActive,CreatedAt)
            //VALUES (@Code,@Name,@GenericName,@UnitCost,@SellingPrice,@ReorderLevel,@IsActive,@CreatedAt)";
            SqlParameter[] parameters = {
                    new SqlParameter("@Code",product.Code),
                    new SqlParameter("@Name", product.Name),
                    new SqlParameter("@GenericName", product.GenericName),//bject)DBNull.Value),
                    new SqlParameter("@UnitCost", product.UnitCost),
                    new SqlParameter("@SellingPrice", product.SellingPrice),
                    new SqlParameter("@ReorderLevel", product.ReorderLevel),
                    new SqlParameter("@IsActive", product.IsActive),
                    new SqlParameter("@CreatedAt",DateTime.UtcNow) };

                  //r"@CreatedAt",(SqlDbType.DateTime2)product.CreatedAt)
            DbHelper.ExecuteNonQuery(query,parameters);
        }  
        public void Update(Product product) {

            string query = @"UPDATE Products SET Code=@Code,Name=@Name,GenericName=@GenericName,UnitCost=@UnitCost,SellingPrice=@SellingPrice,ReorderLevel=@ReorderLevel,IsActive=@IsActive,UpdatedAt=@UpdatedAt 
                             WHERE ProductId=@ProductId";
                 SqlParameter[] parameters = {
                    new SqlParameter("@Code",product.Code),
            new SqlParameter("@Name",product.Name),
                    new SqlParameter("@GenericName",product.GenericName),//bject)DBNull.Value),
                    new SqlParameter("@UnitCost",product.UnitCost),
                    new SqlParameter("@SellingPrice",product.SellingPrice),
                    new SqlParameter("@ReorderLevel",product.ReorderLevel),
                    new SqlParameter("@IsActive",product.IsActive),
                    new SqlParameter("@UpdatedAt",DateTime.Now),
                    new SqlParameter("@ProductId",product.ProductId) };

            DbHelper.ExecuteNonQuery(query, parameters);

        }
 
       public void Delete(int productId)
        {
            string query = "DELETE FROM Products WHERE ProductId=@ProductId";
            SqlParameter[] parameters = {
                new SqlParameter("@ProductId",productId) };

            DbHelper.ExecuteNonQuery(query, parameters);
        }
        public DataTable GetById(int id)
        {
            string query = "SELECT * FROM Products WHERE ProductId=@id";
            SqlParameter[] parameters = { new SqlParameter("@id", id) };
            return DbHelper.ExecuteSelectCommand(query, parameters);
        }
        public DataTable Search(string keyword)
        {
            string query = "@SELECT ProductId,Name,Price FROM Products WHERE Name LIKE @keyword";
            SqlParameter[] parameters = {
            new SqlParameter("@keyword", "%" + keyword + "%")};
            return DbHelper.ExecuteSelectCommand(query, parameters);
        }


    }
 
}
