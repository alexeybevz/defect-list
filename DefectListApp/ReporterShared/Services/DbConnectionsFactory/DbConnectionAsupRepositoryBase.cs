using FirebirdSql.Data.FirebirdClient;

namespace ReporterShared.Services.DbConnectionsFactory
{
    public abstract class DbConnectionAsupRepositoryBase
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;

        public FbConnection DbConnection { get; }

        protected DbConnectionAsupRepositoryBase(IDbConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
            DbConnection = (FbConnection)dbConnectionFactory.CreateDbConnection(DatabaseConnectionName.Asup);
        }

        public FbConnection CreateOpenConnection()
        {
            var conn = (FbConnection)_dbConnectionFactory.CreateDbConnection(DatabaseConnectionName.Asup);
            return (FbConnection)_dbConnectionFactory.OpenDbConnection(conn);
        }
    }
}