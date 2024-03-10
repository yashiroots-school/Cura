using CuraHMS.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace CuraHMS.DAL.Repository
{
    public class ConnectionFactory : IConnectionFactory
    {
        private Dictionary<string, string> _connectionStrings;

        public ConnectionFactory(Dictionary<string, string> connectionStrings)
        {
            _connectionStrings = connectionStrings;
        }

        public IDbConnection GetConnection()
        {


            SqlConnection conn = new SqlConnection(_connectionStrings["myconn"]);
            conn.Open();
            return conn;
        }

        public string GetConnectionString()
        {
            return _connectionStrings["myconn"];
        }
    }
}
