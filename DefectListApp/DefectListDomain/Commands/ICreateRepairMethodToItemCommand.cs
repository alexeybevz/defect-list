using System.Threading.Tasks;
using DefectListDomain.Models;

namespace DefectListDomain.Commands
{
    public interface ICreateRepairMethodToItemCommand
    {
        Task<int> Execute(RepairMethodToItem item);
    }
}
