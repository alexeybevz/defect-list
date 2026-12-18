using System.Data;
using System.Threading.Tasks;

namespace ReporterShared.Services.DbConnectionsFactory
{
    public abstract class DbConnectionPmControlRepositoryBase
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;

        public IDbConnection DbConnection { get; }

        protected DbConnectionPmControlRepositoryBase(IDbConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
            DbConnection = dbConnectionFactory.CreateDbConnection(DatabaseConnectionName.PmControl);
        }

        public IDbConnection CreateOpenConnection()
        {
            var conn = _dbConnectionFactory.CreateDbConnection(DatabaseConnectionName.PmControl);
            return _dbConnectionFactory.OpenDbConnection(conn);
        }

        public async Task<IDbConnection> CreateOpenConnectionAsync()
        {
            var conn = _dbConnectionFactory.CreateDbConnection(DatabaseConnectionName.PmControl);
            return await _dbConnectionFactory.OpenDbConnectionAsync(conn);
        }
    }
}