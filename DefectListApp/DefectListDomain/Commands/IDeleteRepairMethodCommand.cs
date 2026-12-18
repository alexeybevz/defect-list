using System.Threading.Tasks;

namespace DefectListDomain.Commands
{
    public interface IDeleteRepairMethodCommand
    {
        Task Execute(int id);
    }
}
