using System.Collections.Generic;
using System.Threading.Tasks;
using DefectListDomain.Models;

namespace DefectListDomain.Commands
{
    public interface IReplaceRepairMethodToItemBindingsCommand
    {
        Task<IReadOnlyList<RepairMethodToItem>> Execute(IEnumerable<int> existingIds, IList<RepairMethodToItem> items);
    }
}
