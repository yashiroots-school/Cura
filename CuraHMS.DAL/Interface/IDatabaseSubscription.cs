using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.DAL.Interface
{
    public interface IDatabaseSubscription : IDisposable
    {
        void Configure(string connectionString);
    }
}
