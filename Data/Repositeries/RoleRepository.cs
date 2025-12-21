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

    public class RoleRepository
    {

        public DataTable GetAll() => DbHelper.ExecuteSelectCommand("SELECT * FROM Roles");

        public void Add(Role role)
        {
            string query = @"INSERT INTO Roles (Name, Description) VALUES (@Name,@Description)";
            SqlParameter[] parameters = {
                new SqlParameter("@Name", role.Name),
                new SqlParameter("@Description", role.Description ?? (object)DBNull.Value) };
            DbHelper.ExecuteNonQuery(query, parameters);
        }

        public void Update(Role role)
        {
            string query = @"UPDATE Roles SET Name=@Name, Description=@Description 
WHERE RoleId=@RoleId";
            SqlParameter[] parameters = {
                new SqlParameter("@Name", role.Name),
                new SqlParameter("@Description", role.Description ?? (object)DBNull.Value),
                new SqlParameter("@RoleId", role.RoleId)};
            DbHelper.ExecuteNonQuery(query, parameters);
        }
        public void Delete(int roleId)
        {
            string query = "DELETE FROM Roles WHERE RoleId=@RoleId";
            SqlParameter[] parameters = { new SqlParameter("@RoleId", roleId) };
            DbHelper.ExecuteNonQuery(query, parameters);
        }
    }

}
