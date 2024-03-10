using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.DAL.Interface
{
    public interface IDapperUnitOfWork<T> where T : class
    {
        IRepository<T> GetRepository();
        IComplexTypeRepository<T> GetSpRepository();
    }
}
