using Microsoft.Data.SqlClient;
using SqlKata.Execution;
using System.Data;

namespace BlazorApp1.Services
{
    public class SqlKataCrudService: ISqlKataCrud
    {
        private readonly QueryFactory _queryFactory;

        public SqlKataCrudService(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            _queryFactory = new QueryFactory(connection:new SqlConnection(connectionString), new SqlKata.Compilers.SqlServerCompiler());
        }
        public async Task<dynamic> getDatabQuery()
        {
            var query = _queryFactory.Query("TableName").Join("table2", "table2.id", "TableName.id").Select("TableName.*", "table2.ColumnName"); 
            var quer1y = _queryFactory.Select("exe spname @Id", new { Id = "" });
            return query;
        }
    }
}
