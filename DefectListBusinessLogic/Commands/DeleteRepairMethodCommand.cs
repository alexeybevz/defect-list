using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Dapper;
using ReporterBusinessLogic.Services.DbConnectionsFactory;
using DefectListDomain.Commands;

namespace DefectListBusinessLogic.Commands
{
    public class DeleteRepairMethodCommand : DbConnectionPmControlRepositoryBase, IDeleteRepairMethodCommand
    {
        public DeleteRepairMethodCommand(IDbConnectionFactory dbConnectionFactory) : base(dbConnectionFactory) { }

        public async Task Execute(int id)
        {
            var sql = "DELETE FROM RepairMethod WHERE Id = @Id";
            using (var db = await CreateOpenConnectionAsync())
            {
                try
                {
                    await db.ExecuteAsync(sql, new { Id = id });
                }
                catch (SqlException ex) when (ex.Number == 547)
                {
                    throw new InvalidOperationException(
                        "Невозможно удалить рекомендацию: она используется в одной или нескольких привязках к ДСЕ.", ex);
                }
            }
        }
    }
}
