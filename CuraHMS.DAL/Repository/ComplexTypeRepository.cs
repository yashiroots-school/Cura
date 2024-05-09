using CuraHMS.DAL.Interface;
using CuraHMS.DAL.UoW;
using Dapper;
using DapperParameters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace CuraHMS.DAL.Repository
{
    public class ComplexTypeRepository<T> : IComplexTypeRepository<T> where T : class
    {
        protected IConnectionFactory _connectionFactory;
        public ComplexTypeRepository(IConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<T> ExecuteProcedure(string procName, Dictionary<string, string> parameters)
        {
            var dynamicParameters = GetParameters(parameters);
            if (!string.IsNullOrEmpty(procName))
            {
                using (var conn = _connectionFactory.GetConnection())
                {
                    return conn.Query<T>(procName, dynamicParameters, commandTimeout: 180, commandType: CommandType.StoredProcedure);
                }
            }

            return null;
        }

        public async Task<IEnumerable<T>> ExecuteProcedureAsync(string procName, Dictionary<string, string> parameters)
        {

            var dynamicParameters = GetParameters(parameters);

            if (!string.IsNullOrEmpty(procName))
            {
                using (var conn = _connectionFactory.GetConnection())
                {
                    return await conn.QueryAsync<T>(procName, dynamicParameters, commandTimeout: 180, commandType: CommandType.StoredProcedure);
                }
            }

            return null;
        }

        public void RunProcedure(string procName, Dictionary<string, string> parameters)
        {
            var dynamicParameters = GetParameters(parameters);
            if (!string.IsNullOrEmpty(procName))
            {
                using (var conn = _connectionFactory.GetConnection())
                {
                    conn.Execute(procName, dynamicParameters, commandTimeout: 180, commandType: CommandType.StoredProcedure);
                }
            }
        }

        public async Task RunProcedureAsync(string procName, Dictionary<string, string> parameters)
        {
            var dynamicParameters = GetParameters(parameters);

            if (!string.IsNullOrEmpty(procName))
            {
                using (var conn = _connectionFactory.GetConnection())
                {
                    await conn.ExecuteAsync(procName, dynamicParameters, commandTimeout: 180, commandType: CommandType.StoredProcedure);
                }
            }
        }

        public async Task GetMultiResultSetDataAsync(string procName, Dictionary<string, string> parameters, Action<object> action)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var dynamicParameters = GetParameters(parameters);
                var multiResultSet = await conn.QueryMultipleAsync(procName, dynamicParameters, commandTimeout: 180, commandType: CommandType.StoredProcedure);
                action.Invoke(multiResultSet);
            }
        }

        public IEnumerable<T> RunTableValuedProcedure(string procName, Dictionary<string, string> parameters, string udtName, string udtParamName, List<T> tableValuedData)
        {
            var dynamicParameters = GetParameters(parameters);
            dynamicParameters.AddTable(udtParamName, udtName, tableValuedData);

            if (!string.IsNullOrEmpty(procName))
            {
                using (var conn = _connectionFactory.GetConnection())
                {
                    return conn.Query<T>(procName, dynamicParameters, commandTimeout: 180, commandType: CommandType.StoredProcedure);
                }
            }
            return null;
        }

        public void GetMultiResultSetData(string procName, Dictionary<string, string> parameters, Action<object> action)
        {
            using (var conn = _connectionFactory.GetConnection())
            {
                var dynamicParameters = GetParameters(parameters);
                var multiResultSet = conn.QueryMultiple(procName, dynamicParameters, commandTimeout: 180, commandType: CommandType.StoredProcedure);
                action.Invoke(multiResultSet);
            }
        }
        
        private DynamicParameters GetParameters(Dictionary<string, string> param)
        {
            var parameters = new DynamicParameters();
            foreach (var item in param)
            {
                parameters.Add($"@{item.Key}", $"{item.Value}");
            }
            return parameters;
        }

        
    }
}
