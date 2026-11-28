using System.Linq;
using System.Threading.Tasks;
using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.DefectList.ViewModels;
using DefectListWpfControl.DefectList.Views;

namespace DefectListWpfControl.DefectList.Factories
{
    public class RepairMethodListWindowFactory
    {
        private readonly RepairMethodStore _repairMethodStore;

        public RepairMethodListWindowFactory(RepairMethodStore repairMethodStore)
        {
            _repairMethodStore = repairMethodStore;
        }

        public async Task OpenAsync()
        {
            var vm = new RepairMethodListViewModel(_repairMethodStore);
            var window = new RepairMethodListWindow
            {
                DataContext = vm,
                Owner = System.Windows.Application.Current.Windows
                    .OfType<System.Windows.Window>()
                    .FirstOrDefault(candidate => candidate.IsActive)
            };
            window.ShowDialog();
        }
    }
}