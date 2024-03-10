using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CuraHMS.DAL.Interface
{
    public interface IUdtTypeRepository<T, TUdtEntity> where T : class where TUdtEntity : class
    {
        IEnumerable<T> RunTableValuedProcedure(string procName, Dictionary<string, string> parameters, string udtName, string udtParamName, List<TUdtEntity> tableValuedData);
    }
}
