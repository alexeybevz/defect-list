using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using ReporterBusinessLogic.Services.DbConnectionsFactory;
using DefectListDomain.Commands;
using DefectListDomain.Exceptions;
using DefectListDomain.Models;

namespace DefectListBusinessLogic.Commands
{
    public class ReplaceRepairMethodToItemBindingsCommand : DbConnectionPmControlRepositoryBase, IReplaceRepairMethodToItemBindingsCommand
    {
        public ReplaceRepairMethodToItemBindingsCommand(IDbConnectionFactory dbConnectionFactory) : base(dbConnectionFactory) { }

        public async Task<IReadOnlyList<RepairMethodToItem>> Execute(IEnumerable<int> existingIds, IList<RepairMethodToItem> items)
        {
            var ids = existingIds.ToArray();
            var sql = @"INSERT INTO RepairMethodToItem (RootItemId, ParentItem, ChildItem, RepairMethodId)
                        OUTPUT INSERTED.Id, INSERTED.CreateDate
                        VALUES (@RootItemId, @ParentItem, @ChildItem, @RepairMethodId);";

            using (var db = await CreateOpenConnectionAsync())
            using (var tran = db.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    if (ids.Length > 0)
                        await db.ExecuteAsync("DELETE FROM RepairMethodToItem WHERE Id IN @Ids", new { Ids = ids }, tran);

                    var insertedItems = new List<RepairMethodToItem>(items.Count);
                    foreach (var item in items)
                    {
                        var insertedItem = await db.QuerySingleAsync<RepairMethodToItem>(sql, new
                        {
                            item.RootItemId,
                            item.ParentItem,
                            item.ChildItem,
                            item.RepairMethodId
                        }, tran);
                        insertedItems.Add(insertedItem);
                    }

                    tran.Commit();
                    return insertedItems;
                }
                catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                {
                    tran.Rollback();
                    throw new UniqueConstraintViolationException(
                        "Для выбранного ремонтного изделия, сборочной единицы и ДСЕ такая привязка уже существует.");
                }
            }
        }
    }
}
