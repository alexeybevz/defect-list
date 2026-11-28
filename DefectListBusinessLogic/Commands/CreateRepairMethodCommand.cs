using System.Data;
using System.Threading.Tasks;
using Dapper;
using ReporterBusinessLogic.Services.DbConnectionsFactory;
using DefectListDomain.Commands;
using DefectListDomain.Models;

namespace DefectListBusinessLogic.Commands
{
    public class CreateRepairMethodCommand : DbConnectionPmControlRepositoryBase, ICreateRepairMethodCommand
    {
        public CreateRepairMethodCommand(IDbConnectionFactory dbConnectionFactory) : base(dbConnectionFactory) { }

        public async Task<int> Execute(RepairMethod item)
        {
            var sql = @"INSERT INTO RepairMethod (Name) VALUES(@Name); SELECT SCOPE_IDENTITY();";
            using (var db = await CreateOpenConnectionAsync())
            {
                using (var tran = db.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    var id = await db.QuerySingleAsync<int>(sql, new { item.Name }, tran);
                    tran.Commit();
                    return id;
                }
            }
        }
    }
}
