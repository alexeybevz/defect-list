using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using ReporterBusinessLogic.Services.DbConnectionsFactory;
using DefectListDomain.Models;
using DefectListDomain.Queries;

namespace DefectListBusinessLogic.Queries
{
    public class GetAllRepairMethodsQuery : DbConnectionPmControlRepositoryBase, IGetAllRepairMethodsQuery
    {
        public GetAllRepairMethodsQuery(IDbConnectionFactory dbConnectionFactory) : base(dbConnectionFactory) { }

        private readonly string Query = @"SELECT Id, Name FROM RepairMethod";

        public async Task<IEnumerable<RepairMethod>> Execute() => (await DbConnection.QueryAsync<RepairMethod>(Query)).ToList();
    }
}
