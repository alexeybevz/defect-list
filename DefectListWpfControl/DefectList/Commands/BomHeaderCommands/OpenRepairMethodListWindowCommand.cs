using System.Threading.Tasks;
using DefectListWpfControl.DefectList.Factories;
using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.ViewModelImplement;

namespace DefectListWpfControl.DefectList.Commands.BomHeaderCommands
{
    public class OpenRepairMethodListWindowCommand : AsyncCommandBase
    {
        private readonly RepairMethodListWindowFactory _repairMethodListWindowFactory;

        public OpenRepairMethodListWindowCommand(RepairMethodListWindowFactory repairMethodListWindowFactory)
        {
            _repairMethodListWindowFactory = repairMethodListWindowFactory;
        }

        public override async Task ExecuteAsync(object parameter = null)
        {
            await _repairMethodListWindowFactory.OpenAsync();
        }

        public override bool CanExecute(object parameter = null)
        {
            return base.CanExecute(parameter) && PermissionsStore.IsSuperUser;
        }
    }
}