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
    public class UdtTypeRepository<T, TUdtEntity> : IUdtTypeRepository<T, TUdtEntity> where T : class where TUdtEntity: class
    {
        protected IConnectionFactory _connectionFactory;
        public UdtTypeRepository(IConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<T> RunTableValuedProcedure(string procName, Dictionary<string, string> parameters, string udtName, string udtParamName, List<TUdtEntity> tableValuedData)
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
