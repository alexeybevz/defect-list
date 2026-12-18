using System.Linq;
using System.Threading.Tasks;
using Dapper;
using DefectListDomain.Models;
using DefectListDomain.Queries;
using ReporterShared.Services.DbConnectionsFactory;

namespace DefectListBusinessLogic.Queries
{
    public class GetUserQuery : DbConnectionPmControlRepositoryBase, IGetUserQuery
    {
        public GetUserQuery(IDbConnectionFactory dbConnectionFactory) : base(dbConnectionFactory) { }

        public async Task<User> Execute(int id)
        {
            string getUserQuery = @"
                SELECT
	                  u.UserId
	                , u.Login
	                , u.ActiveDirectoryCN
	                , u.Email
	                , u.IsActive
	                , u.CreateDate
	                , u.RecordDate
	                , (SELECT MAX(usl.SignInDate)
	                   FROM dbo.UserSignLog usl
	                   WHERE usl.UserId = u.UserId) AS LastAuthenticationDate
                FROM dbo.Users u
                WHERE u.UserId = @UserId";

            string getRolesQuery = @"
                SELECT r.RoleId, r.RoleName
                FROM dbo.UserRoles ur
                INNER JOIN dbo.Roles r ON r.RoleId = ur.RoleId
                WHERE ur.UserId = @UserId";

            using (var db = await CreateOpenConnectionAsync())
            {
                var user = (await db.QueryAsync<User>(getUserQuery, new { UserId = id })).FirstOrDefault();
                if (user != null)
                    user.Roles = (await db.QueryAsync<Role>(getRolesQuery, new { UserId = user.UserId })).ToList();

                return user;
            }
        }
    }
}