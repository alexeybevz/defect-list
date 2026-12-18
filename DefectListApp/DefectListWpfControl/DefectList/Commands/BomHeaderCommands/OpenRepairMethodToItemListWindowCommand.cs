using System.Threading.Tasks;
using DefectListWpfControl.DefectList.Factories;
using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.ViewModelImplement;

namespace DefectListWpfControl.DefectList.Commands.BomHeaderCommands
{
    public class OpenRepairMethodToItemListWindowCommand : AsyncCommandBase
    {
        private readonly RepairMethodToItemListWindowFactory _repairMethodToItemListWindowFactory;

        public OpenRepairMethodToItemListWindowCommand(RepairMethodToItemListWindowFactory repairMethodToItemListWindowFactory)
        {
            _repairMethodToItemListWindowFactory = repairMethodToItemListWindowFactory;
        }

        public override async Task ExecuteAsync(object parameter = null)
        {
            await _repairMethodToItemListWindowFactory.OpenAsync();
        }

        public override bool CanExecute(object parameter = null)
        {
            return base.CanExecute(parameter) && PermissionsStore.IsSuperUser;
        }
    }
}