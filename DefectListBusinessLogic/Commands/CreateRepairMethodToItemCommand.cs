using System.Data;
using System.Threading.Tasks;
using Dapper;
using ReporterBusinessLogic.Services.DbConnectionsFactory;
using DefectListDomain.Commands;
using DefectListDomain.Models;

namespace DefectListBusinessLogic.Commands
{
    public class CreateRepairMethodToItemCommand : DbConnectionPmControlRepositoryBase, ICreateRepairMethodToItemCommand
    {
        public CreateRepairMethodToItemCommand(IDbConnectionFactory dbConnectionFactory) : base(dbConnectionFactory) { }

        public async Task<int> Execute(RepairMethodToItem item)
        {
            var sql = @"INSERT INTO RepairMethodToItem (RootItemId, ParentItem, ChildItem, RepairMethodId) VALUES(@RootItemId, @ParentItem, @ChildItem, @RepairMethodId); SELECT SCOPE_IDENTITY();";
            using (var db = await CreateOpenConnectionAsync())
            {
                using (var tran = db.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    var id = await db.QuerySingleAsync<int>(sql, new { item.RootItemId, item.ParentItem, item.ChildItem, item.RepairMethodId }, tran);
                    tran.Commit();
                    return id;
                }
            }
        }
    }
}
