using System.Linq;
using System.Threading.Tasks;
using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.DefectList.ViewModels;
using DefectListWpfControl.DefectList.Views;

namespace DefectListWpfControl.DefectList.Factories
{
    public class RepairMethodToItemListWindowFactory
    {
        private readonly RepairMethodToItemStore _repairMethodToItemStore;
        private readonly RepairMethodStore _repairMethodStore;
        private readonly ProductsStore _productsStore;
        private readonly RootItemsStore _rootItemsStore;

        public RepairMethodToItemListWindowFactory(
            RepairMethodToItemStore repairMethodToItemStore,
            RepairMethodStore repairMethodStore,
            ProductsStore productsStore,
            RootItemsStore rootItemsStore)
        {
            _repairMethodToItemStore = repairMethodToItemStore;
            _repairMethodStore = repairMethodStore;
            _productsStore = productsStore;
            _rootItemsStore = rootItemsStore;
        }

        public async Task OpenAsync()
        {
            var vm = new RepairMethodToItemListViewModel(
                _repairMethodToItemStore,
                _repairMethodStore,
                _productsStore,
                _rootItemsStore);

            var window = new RepairMethodToItemListWindow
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