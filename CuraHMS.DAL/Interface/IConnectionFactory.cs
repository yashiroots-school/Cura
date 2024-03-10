using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CuraHMS.DAL.Interface
{
    public interface IConnectionFactory
    {
        IDbConnection GetConnection();
        string GetConnectionString();
    }
}
