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
    public class UserRepository
    {
         
        public DataTable GetAll() => DbHelper.ExecuteSelectCommand("SELECT * FROM Users");

        public void Add(User user)
        {
            string query = @"INSERT INTO Users (Username, PasswordHash, PasswordSalt,RoleId, FullName, Email, IsActive, CreatedAt)
           VALUES(@Username,@PasswordHash,@PasswordSalt,@RoleId,@FullName, @Email, @IsActive, @CreatedAt)";
            SqlParameter[] parameters = {
                new SqlParameter("@Username", user.Username),
                new SqlParameter("@PasswordHash", user.PasswordHash),
                new SqlParameter("@PasswordSalt", user.PasswordSalt),
                new SqlParameter("@RoleId", user.RoleId),
                new SqlParameter("@FullName", user.FullName),//(object)DBNull.Value),
                new SqlParameter("@Email", user.Email),//(object)DBNull.Value),
                new SqlParameter("@IsActive", user.IsActive),
                new SqlParameter("@CreatedAt", user.CreatedAt)};
            DbHelper.ExecuteNonQuery(query, parameters);
        }
        public void Update(User user)
        {
            string query = @"UPDATE Users SET Username=@Username, RoleId=@RoleId, 
FullName=@FullName, Email=@Email, IsActive=@IsActive 
                             WHERE UserId=@UserId";
            SqlParameter[] parameters = {
                new SqlParameter("@Username", user.Username),
                new SqlParameter("@RoleId", user.RoleId),
                new SqlParameter("@FullName", user.FullName),//(object)DBNull.Value),
                new SqlParameter("@Email", user.Email),//(object)DBNull.Value),
                new SqlParameter("@IsActive", user.IsActive),
                new SqlParameter("@UserId", user.UserId)};
            DbHelper.ExecuteNonQuery(query, parameters);
        }
    }
}