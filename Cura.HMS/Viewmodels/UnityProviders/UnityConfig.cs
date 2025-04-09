using CuraHMS.DAL.Interface;
using CuraHMS.DAL.Repository;
using CuraHMS.DAL.UoW;
using Microsoft.AspNetCore.Http;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Viewmodels.UnityProviders
{
    public class UnityConfig
    {
        public static void Register(IUnityContainer container)
        {
            container.RegisterType(typeof(IUnitOfWork), typeof(UnitOfWork));
            container.RegisterType(typeof(IRepository<>), typeof(Repository<>));
            container.RegisterType(typeof(IComplexTypeRepository<>), typeof(ComplexTypeRepository<>));
            container.RegisterType(typeof(IUdtTypeRepository<,>), typeof(UdtTypeRepository<,>));

            // https://github.com/aspnet/Hosting/issues/793
            // the IHttpContextAccessor service is not registered by default.
            // the clientId/clientIp resolvers use it.
            container.RegisterType<IHttpContextAccessor, HttpContextAccessor>(new ContainerControlledLifetimeManager());

        }
    }
}
