using CuraHMS.DAL.Interface;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.DAL.UoW
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly IUnityContainer _container;

        public UnitOfWork(IUnityContainer container)
        {
            _container = container;
        }

        public IRepository<T> GetRepository<T>() where T : class
        {
            return _container.Resolve<IRepository<T>>(new ResolverOverride[]{
                    new ParameterOverride("unitOfWork", this)
                });
        }

        public IComplexTypeRepository<T> GetSpRepository<T>() where T : class
        {
            return _container.Resolve<IComplexTypeRepository<T>>(new ResolverOverride[]{
                    new ParameterOverride("unitOfWork", this)
                });
        }

        public IUdtTypeRepository<T, TudtEntity> GetUdtSpRepository<T, TudtEntity>() where T : class where TudtEntity : class
        {
            return _container.Resolve<IUdtTypeRepository<T, TudtEntity>>(new ResolverOverride[]{
                    new ParameterOverride("unitOfWork", this)
                });
        }
    }
}
