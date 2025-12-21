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
    public class CustomerRepository
    {
        public DataTable GetAll() => DbHelper.ExecuteSelectCommand("SELECT * FROM Customers");

        public void Add(Customer customer)
        {
            string query = @"INSERT INTO Customers (Name, Phone, Email, Address, IsActive,CreatedAt)
                     VALUES (@Name, @Phone, @Email, @Address, @IsActive,@CreatedAt)";
            SqlParameter[] parameters = {
                new SqlParameter("@Name",customer.Name),
                new SqlParameter("@Phone",customer.Phone),//(object)DBNull.Value),
                new SqlParameter("@Email",customer.Email),//bject)DBNull.Value),
                new SqlParameter("@Address",customer.Address),//(object)DBNull.Value),
                new SqlParameter("@IsActive",customer.IsActive),
                new SqlParameter("@CreatedAt",customer.CreatedAt)};
            DbHelper.ExecuteNonQuery(query,parameters); 
        }




        public void Update(Customer customer)
        {

            string query = @"UPDATE Customers SET Name=@Name, Phone=@Phone, 
            Email=@Email, Address=@Address, IsActive=@IsActive 
                                         WHERE CustomerId=@CustomerId";
            SqlParameter[] parameters = {
                    new SqlParameter("@Name", customer.Name),
                    new SqlParameter("@Phone", customer.Phone),//(object)DBNull.Value),
                    new SqlParameter("@Email", customer.Email),//(object)DBNull.Value),
                    new SqlParameter("@Address", customer.Address),//(object)DBNull.Value),
                    new SqlParameter("@IsActive", customer.IsActive),
                    new SqlParameter("@CustomerId", customer.CustomerId)};
            DbHelper.ExecuteNonQuery(query, parameters);
        }

        public void Delete(int customerId)
        {

            string query = "DELETE FROM Customers WHERE CustomerId=@CustomerId";
            SqlParameter[] parameters = {
    new SqlParameter("@CustomerId",customerId)};

            DbHelper.ExecuteNonQuery(query,parameters);
        }
    }
}