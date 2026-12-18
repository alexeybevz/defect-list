using System.Collections.Generic;
using System.Threading.Tasks;
using DefectListDomain.Models;

namespace DefectListDomain.Commands
{
    public interface IUpdateMeasurementMapDictionaryCommand
    {
        Task ExecuteAsync(MeasurementMapDictionary dictionary, IReadOnlyList<RootItem> rootItems, string updatedBy);
    }
}