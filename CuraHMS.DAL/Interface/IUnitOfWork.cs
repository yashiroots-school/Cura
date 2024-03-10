using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.DAL.Interface
{
    public interface IUnitOfWork
    {
        IRepository<T> GetRepository<T>() where T : class;
        IComplexTypeRepository<T> GetSpRepository<T>() where T : class;
        IUdtTypeRepository<T, TudtEntity> GetUdtSpRepository<T, TudtEntity>() where T : class where TudtEntity : class;
    }
}
