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



namespace PharmaManagement.Data.Repositeries
{
    public class SupplierRepository
    {
         
    
        public DataTable GetAll() => DbHelper.ExecuteSelectCommand("SELECT * FROM Suppliers");

        public void Add(Supplier supplier)
        {
            string query = @"INSERT INTO Suppliers (Name,ContactName,Phone,Email,Address,IsActive,CreatedAt)
                                 VALUES (@Name,@ContactName,@Phone,@Email,@Address,@IsActive,@CreatedAt)";
            SqlParameter[] parameters = {
                new SqlParameter("@Name", supplier.Name),
                         new SqlParameter("@ContactName", supplier.ContactName),//bject)DBNull.Value),
                         new SqlParameter("@Phone", supplier.Phone),//(object)DBNull.Value),
                         new SqlParameter("@Email", supplier.Email),//(object)DBNull.Value),
                         new SqlParameter("@Address", supplier.Address),//(object)DBNull.Value),
                         new SqlParameter("@IsActive", supplier.IsActive),
                         new SqlParameter("@CreatedAt", supplier.CreatedAt)};
            DbHelper.ExecuteNonQuery(query, parameters);
        }




         public void Update(Supplier supplier)
        {
            string query = @"UPDATE Suppliers SET Name=@Name, 
                ContactName=@ContactName, Phone=@Phone, Email=@Email, Address=@Address, 
                IsActive=@IsActive  WHERE SupplierId=@SupplierId";
            SqlParameter[] parameters = {
                new SqlParameter("@Name", supplier.Name),
                new SqlParameter("@ContactName", supplier.ContactName),//bject)DBNull.Value),
                new SqlParameter("@Phone", supplier.Phone),//(object)DBNull.Value),
                new SqlParameter("@Email", supplier.Email),//(object)DBNull.Value),
                new SqlParameter("@Address", supplier.Address),//object)DBNull.Value),
                new SqlParameter("@IsActive", supplier.IsActive),
                new SqlParameter("@SupplierId", supplier.SupplierId) };
            DbHelper.ExecuteNonQuery(query, parameters);
        }

        public void Delete(int supplierId)
        {
            string query = "DELETE FROM Suppliers WHERE SupplierId=@SupplierId";
            SqlParameter[] parameters = {
    new SqlParameter("@SupplierId", supplierId) };
            DbHelper.ExecuteNonQuery(query, parameters);
        }

    }

}
