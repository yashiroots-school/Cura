using Cura.HMS.Models.Context;
using CuraHMS.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace CuraHMS.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private DbSet<T> entities;
        private bool _isDisposed;


        public Repository(IRepository<CuraDbContext>)
        {

        }

        public T FirstOrDefault(Expression<Func<T, bool>> predicate)
        {
            throw new NotImplementedException();
        }
    }
}
