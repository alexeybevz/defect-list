using System.Data;
using System.Threading.Tasks;

namespace ReporterShared.Services.DbConnectionsFactory
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateDbConnection(DatabaseConnectionName connectionName);
        IDbConnection OpenDbConnection(IDbConnection conn);
        Task<IDbConnection> OpenDbConnectionAsync(IDbConnection conn);
    }
}