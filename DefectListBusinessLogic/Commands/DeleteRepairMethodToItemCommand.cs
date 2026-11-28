using System.Threading.Tasks;
using Dapper;
using ReporterBusinessLogic.Services.DbConnectionsFactory;
using DefectListDomain.Commands;

namespace DefectListBusinessLogic.Commands
{
    public class DeleteRepairMethodToItemCommand : DbConnectionPmControlRepositoryBase, IDeleteRepairMethodToItemCommand
    {
        public DeleteRepairMethodToItemCommand(IDbConnectionFactory dbConnectionFactory) : base(dbConnectionFactory) { }

        public async Task Execute(int id)
        {
            var sql = "DELETE FROM RepairMethodToItem WHERE Id = @Id";
            using (var db = await CreateOpenConnectionAsync())
            {
                await db.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}
