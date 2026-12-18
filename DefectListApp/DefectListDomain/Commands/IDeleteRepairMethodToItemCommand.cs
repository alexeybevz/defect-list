using System.Threading.Tasks;

namespace DefectListDomain.Commands
{
    public interface IDeleteRepairMethodToItemCommand
    {
        Task Execute(int id);
    }
}
