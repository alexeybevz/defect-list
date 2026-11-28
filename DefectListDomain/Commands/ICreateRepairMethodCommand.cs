using System.Threading.Tasks;
using DefectListDomain.Models;

namespace DefectListDomain.Commands
{
    public interface ICreateRepairMethodCommand
    {
        Task<int> Execute(RepairMethod item);
    }
}
