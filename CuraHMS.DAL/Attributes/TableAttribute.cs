using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.DAL.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public class TableAttribute : Attribute
    {
        public string Name { get; set; }
    }
}
