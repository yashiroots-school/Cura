using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace CuraHMS.Repository.Interface
{
    public interface IRepository<T> where T: class
    {
        T FirstOrDefault(Expression<Func<T, bool>> predicate);
    }
}
