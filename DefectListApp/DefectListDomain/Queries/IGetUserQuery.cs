using System.Threading.Tasks;
using DefectListDomain.Models;

namespace DefectListDomain.Queries
{
    public interface IGetUserQuery
    {
        Task<User> Execute(int id);
    }
}