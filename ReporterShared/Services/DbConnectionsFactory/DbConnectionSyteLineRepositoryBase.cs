using System.Data;
using System.Threading.Tasks;

namespace ReporterShared.Services.DbConnectionsFactory
{
    public abstract class DbConnectionSyteLineRepositoryBase
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;

        public IDbConnection DbConnection { get; }

        protected DbConnectionSyteLineRepositoryBase(IDbConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
            DbConnection = dbConnectionFactory.CreateDbConnection(DatabaseConnectionName.SyteLine);
        }

        public IDbConnection CreateOpenConnection()
        {
            var conn = _dbConnectionFactory.CreateDbConnection(DatabaseConnectionName.SyteLine);
            return _dbConnectionFactory.OpenDbConnection(conn);
        }

        public async Task<IDbConnection> CreateOpenConnectionAsync()
        {
            var conn = _dbConnectionFactory.CreateDbConnection(DatabaseConnectionName.SyteLine);
            return await _dbConnectionFactory.OpenDbConnectionAsync(conn);
        }
    }
}