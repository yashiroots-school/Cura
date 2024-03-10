using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CuraHMS.DAL.Interface
{
    public interface IComplexTypeRepository<T> where T : class
    {
        IEnumerable<T> ExecuteProcedure(string procName, Dictionary<string, string> parameters);
        Task<IEnumerable<T>> ExecuteProcedureAsync(string procName, Dictionary<string, string> parameters);

        void RunProcedure(string procName, Dictionary<string, string> parameters);
        Task RunProcedureAsync(string procName, Dictionary<string, string> parameters);
        Task GetMultiResultSetDataAsync(string procName, Dictionary<string, string> parameters, Action<object> action);
        void GetMultiResultSetData(string procName, Dictionary<string, string> parameters, Action<object> action);
        IEnumerable<T> RunTableValuedProcedure(string procName, Dictionary<string, string> parameters, string udtName, string udtParamName, List<T> tableValuedData);
    }
}
