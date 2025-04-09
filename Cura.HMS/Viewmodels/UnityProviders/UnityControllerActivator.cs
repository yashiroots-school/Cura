using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Viewmodels.UnityProviders
{
    public class UnityControllerActivator : IControllerActivator
    {
        private IUnityContainer _unityContainer;

        public UnityControllerActivator(IUnityContainer container)
        {
            _unityContainer = container;
        }

        #region Implementation of IControllerActivator

        public object Create(ControllerContext context)
        {
            return _unityContainer.Resolve(context.ActionDescriptor.ControllerTypeInfo.AsType());
        }


        public void Release(ControllerContext context, object controller)
        {
            //ignored
        }

        #endregion
    }
}
