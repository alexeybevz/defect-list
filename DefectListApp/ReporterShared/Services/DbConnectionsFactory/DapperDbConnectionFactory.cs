using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Threading.Tasks;
using FirebirdSql.Data.FirebirdClient;

namespace ReporterShared.Services.DbConnectionsFactory
{
    public class DapperDbConnectionFactory : IDbConnectionFactory
    {
        private const string SqlServerProviderName = "system.data.sqlclient";
        private const string FirebirdProviderName = "firebirdsql.data.firebirdclient";

        private readonly IDictionary<DatabaseConnectionName, ConnectionStringSettings> _connections;

        public DapperDbConnectionFactory(IDictionary<DatabaseConnectionName, ConnectionStringSettings> connections)
        {
            _connections = connections;
        }

        public IDbConnection CreateDbConnection(DatabaseConnectionName connectionName)
        {
            ConnectionStringSettings settings;
            if (!_connections.TryGetValue(connectionName, out settings))
                throw new ArgumentNullException();

            var provider = settings.ProviderName.ToLower();

            switch (provider)
            {
                case SqlServerProviderName:
                    return new SqlConnection(settings.ConnectionString);
                case FirebirdProviderName:
                    return new FbConnection(settings.ConnectionString);
                default:
                    throw new Exception("Provider name not identified from connection string");
            }
        }

        public IDbConnection OpenDbConnection(IDbConnection conn)
        {
            conn.Open();
            return conn;
        }

        public async Task<IDbConnection> OpenDbConnectionAsync(IDbConnection conn)
        {
            await ((DbConnection)conn).OpenAsync();
            return conn;
        }
    }
}