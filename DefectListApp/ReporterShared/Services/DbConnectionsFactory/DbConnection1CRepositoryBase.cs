using System.Data;
using System.Threading.Tasks;

namespace ReporterShared.Services.DbConnectionsFactory
{
    public class DbConnection1CRepositoryBase
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;

        public IDbConnection DbConnection { get; }

        protected DbConnection1CRepositoryBase(IDbConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
            DbConnection = dbConnectionFactory.CreateDbConnection(DatabaseConnectionName.OneC);
        }

        public IDbConnection CreateOpenConnection()
        {
            var conn = _dbConnectionFactory.CreateDbConnection(DatabaseConnectionName.OneC);
            return _dbConnectionFactory.OpenDbConnection(conn);
        }

        public async Task<IDbConnection> CreateOpenConnectionAsync()
        {
            var conn = _dbConnectionFactory.CreateDbConnection(DatabaseConnectionName.OneC);
            return await _dbConnectionFactory.OpenDbConnectionAsync(conn);
        }
    }
}