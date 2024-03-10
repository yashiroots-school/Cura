using CuraHMS.DAL.Attributes;
using CuraHMS.DAL.Interface;
using CuraHMS.DAL.QueryHelper;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CuraHMS.DAL.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {

        private string _table;
        private string _tableIdentifierColumn;
        private List<string> _tableColumns;
        private List<string> _readOnlyColumns;
        protected IConnectionFactory _connectionFactory;
        private bool _identityEnabled = true;
        public Repository(IConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
            Setup();
        }

        private void Setup()
        {
            try
            {
                _table = GetTableName();
                _tableIdentifierColumn = GetTableIdentifierColumn();
                _readOnlyColumns = GetTableReadOnlyColumns();
                _tableColumns = GetTableColumns();
            }
            catch { }
        }

        private string GetTableName()
        {
            var type = typeof(T);
            var attribute = (TableAttribute)Attribute.GetCustomAttribute(type, typeof(TableAttribute));
            return attribute?.Name;
        }

        private string GetTableIdentifierColumn()
        {
            var properties = typeof(T)
                    .GetProperties()
                    .Where(prop => (IdentifierAttribute)Attribute.GetCustomAttribute(prop, typeof(IdentifierAttribute)) != null);

            var identityProp = properties.FirstOrDefault();
            if (identityProp != null)
            {
                _identityEnabled = identityProp.PropertyType.Name.Contains("Int");
                return properties.Select(prop => prop?.Name)
                        .FirstOrDefault();
            }
            return null;
            //return typeof(T)
            //        .GetProperties()
            //        .Where(prop => (IdentifierAttribute)Attribute.GetCustomAttribute(prop, typeof(IdentifierAttribute)) != null)
            //        .Select(prop => prop?.Name)
            //        .FirstOrDefault();
        }

        private List<string> GetTableColumns()
        {
            return typeof(T)
                    .GetProperties()
                    .Where(prop => prop.Name != _tableIdentifierColumn)
                    .Where(prop => (ExcludeAttribute)Attribute.GetCustomAttribute(prop, typeof(ExcludeAttribute)) == null)
                    .Select(prop => prop?.Name)
                    .ToList();
        }

        private List<string> GetTableReadOnlyColumns()
        {
            return typeof(T)
                    .GetProperties()
                    .Where(prop => (ReadOnlyAttribute)Attribute.GetCustomAttribute(prop, typeof(ReadOnlyAttribute)) != null)
                    .Select(prop => prop?.Name)
                    .ToList();
        }

        public bool HasIdentityInsert { get; set; }

        public T Create(T entity)
        {
            string query = GenerateCreateQuery();

            using (var conn = _connectionFactory.GetConnection())
            {

                var result = conn.Query<T>(query, entity, commandType: CommandType.Text);
                return result.First();
            }
        }

        public async Task<T> CreateAsync(T entity)
        {
            string query = GenerateCreateQuery();
            using (var conn = _connectionFactory.GetConnection())
            {
                var result = await conn.QueryAsync<T>(sql: query, param: entity, commandType: CommandType.Text);
                return result.First();
            }
        }

        public bool BulkImport(List<T> entities)
        {
            // Make Datatable
            var dataTable = CreateDataTable(entities);

            // Bulk insert from DT to Destimation Table
            using (var conn = new SqlConnection(_connectionFactory.GetConnectionString()))
            {
                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(conn))
                {
                    conn.Open();
                    bulkCopy.BatchSize = 1000;
                    bulkCopy.DestinationTableName = GetTableName();
                    bulkCopy.ColumnMappings.Add(new SqlBulkCopyColumnMapping(_tableIdentifierColumn, _tableIdentifierColumn));
                    foreach (var column in _tableColumns)
                    {
                        if (dataTable.Columns.Contains(column))
                        {
                            bulkCopy.ColumnMappings.Add(new SqlBulkCopyColumnMapping(column, column));
                        }
                    }

                    bulkCopy.WriteToServer(dataTable);
                }
            }

            return true;
        }

        public async Task BulkImportAsync(List<T> entities)
        {
            // Make Datatable
            var dataTable = CreateDataTable(entities);

            // Bulk insert from DT to Destimation Table
            using (var conn = new SqlConnection(_connectionFactory.GetConnectionString()))
            {
                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(conn))
                {
                    await conn.OpenAsync();
                    bulkCopy.BatchSize = 1000;
                    bulkCopy.DestinationTableName = GetTableName();
                    bulkCopy.ColumnMappings.Add(new SqlBulkCopyColumnMapping(_tableIdentifierColumn, _tableIdentifierColumn));
                    foreach (var column in _tableColumns)
                    {
                        if (dataTable.Columns.Contains(column))
                        {
                            bulkCopy.ColumnMappings.Add(new SqlBulkCopyColumnMapping(column, column));
                        }
                    }

                    await bulkCopy.WriteToServerAsync(dataTable);
                }
            }
        }

        public int Update(T entity)
        {
            var result = 0;

            var query = GenerateUpdateQuery();

            using (var conn = _connectionFactory.GetConnection())
            {

                result = conn.Execute(query, entity, commandType: CommandType.Text);
            }

            return result;
        }

        public async Task<int> UpdateAsync(T entity)
        {
            var result = 0;

            var query = GenerateUpdateQuery();

            using (var conn = _connectionFactory.GetConnection())
            {

                result = await conn.ExecuteAsync(query, entity, commandType: CommandType.Text);
            }

            return result;
        }

        public int Delete(int id)
        {
            var result = 0;
            var query = $"DELETE FROM {_table} WHERE {_tableIdentifierColumn} = @id";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = conn.Execute(query, new { id }, commandType: CommandType.Text);
            }

            return result;
        }

        public int SoftDelete(int id)
        {
            var result = 0;
            var query = $"UPDATE {_table} SET IsDeleted = 1, DeletedOn = GETUTCDATE() WHERE {_tableIdentifierColumn} = @id";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = conn.Execute(query, new { id }, commandType: CommandType.Text);
            }

            return result;
        }

        public async Task<int> DeleteAsync(int id)
        {
            var result = 0;
            var query = $"DELETE FROM {_table} WHERE {_tableIdentifierColumn} = @id";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = await conn.ExecuteAsync(query, new { id }, commandType: CommandType.Text);
            }

            return result;
        }

        public async Task<int> SoftDeleteAsync(int id)
        {
            var result = 0;
            var query = $"UPDATE {_table} SET IsDeleted = 1, DeletedOn = GETUTCDATE() WHERE {_tableIdentifierColumn} = @id";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = await conn.ExecuteAsync(query, new { id }, commandType: CommandType.Text);
            }

            return result;
        }

        public int Delete(Guid id)
        {
            var result = 0;
            var query = $"DELETE FROM {_table} WHERE {_tableIdentifierColumn} = @id";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = conn.Execute(query, new { id }, commandType: CommandType.Text);
            }

            return result;
        }

        public async Task<int> DeleteAsync(Guid id)
        {
            var result = 0;
            var query = $"DELETE FROM {_table} WHERE {_tableIdentifierColumn} = @id";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = await conn.ExecuteAsync(query, new { id }, commandType: CommandType.Text);
            }

            return result;
        }

        public int SoftDelete(Guid id)
        {
            var result = 0;
            var query = $"UPDATE {_table} SET IsDeleted = 1, DeletedOn = GETUTCDATE() WHERE {_tableIdentifierColumn} = @id";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = conn.Execute(query, new { id }, commandType: CommandType.Text);
            }

            return result;
        }

        public async Task<int> SoftDeleteAsync(Guid id)
        {
            var result = 0;
            var query = $"UPDATE {_table} SET IsDeleted = 1, DeletedOn = GETUTCDATE() WHERE {_tableIdentifierColumn} = @id";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = await conn.ExecuteAsync(query, new { id }, commandType: CommandType.Text);
            }

            return result;
        }

        public bool Any(Expression<Func<T, bool>> predicatExpression)
        {
            var translator = new QueryTranslator();
            string whereClause = translator.Translate(predicatExpression);
            var query = $"SELECT {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK) WHERE {whereClause}";


            using (var conn = _connectionFactory.GetConnection())
            {

                return (conn.Query<T>(query, commandType: CommandType.Text)).Any();
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicatExpression)
        {
            var translator = new QueryTranslator();
            string whereClause = translator.Translate(predicatExpression);
            var query = $"SELECT {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK) WHERE {whereClause}";


            using (var conn = _connectionFactory.GetConnection())
            {

                return (await conn.QueryAsync<T>(query, commandType: CommandType.Text)).Any();
            }
        }

        public IEnumerable<T> GetAll()
        {
            IEnumerable<T> result;
            var query = $"SELECT {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK)";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = conn.Query<T>(query, commandType: CommandType.Text);
            }

            return result;
        }
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            IEnumerable<T> result;
            var query = $"SELECT {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK) WHERE IsDeleted = 0";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = await conn.QueryAsync<T>(query, commandType: CommandType.Text);
            }

            return result;
        }

        public IEnumerable<T> Find(Expression<Func<T, bool>> predicatExpression)
        {
            IEnumerable<T> result;

            var translator = new QueryTranslator();
            string whereClause = translator.Translate(predicatExpression);
            var query = $"SELECT {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK) WHERE {whereClause}";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = conn.Query<T>(query, commandType: CommandType.Text);
            }

            return result;
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicatExpression)
        {
            IEnumerable<T> result;

            var translator = new QueryTranslator();
            string whereClause = translator.Translate(predicatExpression);
            var query = $"SELECT {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK) WHERE {whereClause}";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = await conn.QueryAsync<T>(query, commandType: CommandType.Text);
            }

            return result;
        }

        public T GetById(int id)
        {
            T result;
            var query = $"SELECT {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK) WHERE {_tableIdentifierColumn} = @id";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = (conn.Query<T>(query, new { id }, commandType: CommandType.Text)).FirstOrDefault();
            }

            return result;
        }
        public async Task<T> GetByIdAsync(int id)
        {
            T result;
            var query = $"SELECT {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK) WHERE {_tableIdentifierColumn} = @id AND IsDeleted = 0";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = (await conn.QueryAsync<T>(query, new { id }, commandType: CommandType.Text)).FirstOrDefault();
            }

            return result;
        }

        public T GetById(long id)
        {
            T result;
            var query = $"SELECT {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK) WHERE {_tableIdentifierColumn} = @id AND IsDeleted = 0";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = (conn.Query<T>(query, new { id }, commandType: CommandType.Text)).FirstOrDefault();
            }

            return result;
        }

        public T GetById(Guid id)
        {
            T result;
            var query = $"SELECT {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK) WHERE {_tableIdentifierColumn} = '@id' AND IsDeleted = 0";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = (conn.Query<T>(query, new { id }, commandType: CommandType.Text)).FirstOrDefault();
            }

            return result;
        }

        public async Task<T> GetByIdAsync(long id)
        {
            T result;
            var query = $"SELECT {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK) WHERE {_tableIdentifierColumn} = @id AND IsDeleted = 0";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = (await conn.QueryAsync<T>(query, new { id }, commandType: CommandType.Text)).FirstOrDefault();
            }

            return result;
        }

        public async Task<T> GetByIdAsync(Guid id)
        {
            T result;
            var query = $"SELECT {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK) WHERE {_tableIdentifierColumn} = '@id' AND IsDeleted = 0";

            using (var conn = _connectionFactory.GetConnection())
            {

                result = (await conn.QueryAsync<T>(query, new { id }, commandType: CommandType.Text)).FirstOrDefault();
            }

            return result;
        }

        public T FirstOrDefault(Expression<Func<T, bool>> predicatExpression)
        {
            T result = null;

            var translator = new QueryTranslator();
            string whereClause = translator.Translate(predicatExpression);
            var query = $"SELECT TOP 1 {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK) WHERE {whereClause}";

            using (var conn = _connectionFactory.GetConnection())
            {

                var results = conn.Query<T>(query, commandType: CommandType.Text);
                if (results != null && results.Any())
                {
                    result = results.First();
                }
            }

            return result;
        }

        public async Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicatExpression)
        {
            T result = null;

            var translator = new QueryTranslator();
            string whereClause = translator.Translate(predicatExpression);
            var query = $"SELECT TOP 1 {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK) WHERE {whereClause}";

            using (var conn = _connectionFactory.GetConnection())
            {

                var results = await conn.QueryAsync<T>(query, commandType: CommandType.Text);
                if (results != null && results.Any())
                {
                    result = results.First();
                }
                conn.Close();
            }

            return result;
        }

        private string GenerateCreateQuery()
        {
            var query =
                "INSERT " + _table + " (" + string.Join(", ", _tableColumns.Where(x => !_readOnlyColumns.Any(y => y == x))) + ") " +
                "VALUES (" + string.Join(", ", _tableColumns.Select(c => "@" + c)) + "); ";

            query += $"SELECT {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK) WHERE {_tableIdentifierColumn} = SCOPE_IDENTITY();";

            if (HasIdentityInsert)
            {
                query = $"SET IDENTITY_INSERT [dbo].[{_table}] ON; ";
                query += "INSERT " + _table + " (" + _tableIdentifierColumn + "," + string.Join(", ", _tableColumns.Where(x => !_readOnlyColumns.Any(y => y == x))) + ") " +
                "VALUES (@" + _tableIdentifierColumn + "," + string.Join(", ", _tableColumns.Select(c => "@" + c)) + "); ";
                query += $" SET IDENTITY_INSERT [dbo].[{_table}] OFF;";
                query += $"SELECT {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK) WHERE {_tableIdentifierColumn} = @{_tableIdentifierColumn};";
            }
            if (!_identityEnabled)
            {
                query = "INSERT " + _table + " (" + _tableIdentifierColumn + "," + string.Join(", ", _tableColumns.Where(x => !_readOnlyColumns.Any(y => y == x))) + ") " +
               "VALUES (@" + _tableIdentifierColumn + "," + string.Join(", ", _tableColumns.Select(c => "@" + c)) + "); ";
                query += $"SELECT {_tableIdentifierColumn}, {string.Join(",", _tableColumns)} FROM {_table} WITH (NOLOCK) WHERE {_tableIdentifierColumn} = @{_tableIdentifierColumn};";

            }

            return query;
        }

        private string GenerateUpdateQuery()
        {
            var query =
                "UPDATE " + _table +
                " SET " + string.Join(", ", _tableColumns.Where(x => !_readOnlyColumns.Any(y => y == x)).Select(c => $"{c} = @{c}")) +
                " WHERE " + _tableIdentifierColumn + " = @" + _tableIdentifierColumn;

            if (HasIdentityInsert)
            {
                query = $"SET IDENTITY_INSERT [dbo].[{_table}] ON; ";
                query += "UPDATE " + _table +
                " SET " + string.Join(", ", _tableColumns.Where(x => !_readOnlyColumns.Any(y => y == x)).Select(c => $"{c} = @{c}")) +
                " WHERE " + _tableIdentifierColumn + " = @" + _tableIdentifierColumn;
                query += $"; SET IDENTITY_INSERT [dbo].[{_table}] OFF;";
            }
            return query;
        }

        private static DataTable CreateDataTable<T>(IEnumerable<T> list)
        {
            Type type = typeof(T);
            var properties = type.GetProperties();

            DataTable dataTable = new DataTable();
            foreach (PropertyInfo info in properties)
            {
                dataTable.Columns.Add(new DataColumn(info.Name, Nullable.GetUnderlyingType(info.PropertyType) ?? info.PropertyType));
            }

            foreach (T entity in list)
            {
                object[] values = new object[properties.Length];
                for (int i = 0; i < properties.Length; i++)
                {
                    values[i] = properties[i].GetValue(entity);
                }

                dataTable.Rows.Add(values);
            }

            return dataTable;
        }
    }
}
