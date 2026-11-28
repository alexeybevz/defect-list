using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using ReporterBusinessLogic.Services.DbConnectionsFactory;
using DefectListDomain.Models;
using DefectListDomain.Queries;

namespace DefectListBusinessLogic.Queries
{
    public class GetAllRepairMethodToItemQuery : DbConnectionPmControlRepositoryBase, IGetAllRepairMethodToItemQuery
    {
        public GetAllRepairMethodToItemQuery(IDbConnectionFactory dbConnectionFactory) : base(dbConnectionFactory) { }

        private readonly string Query = @"
            SELECT Id, RootItemId, ParentItem, ChildItem, RepairMethodId, CreateDate
            FROM RepairMethodToItem";

        public async Task<IEnumerable<RepairMethodToItem>> Execute() => (await DbConnection.QueryAsync<RepairMethodToItem>(Query)).ToList();
    }
}
