using System.Threading.Tasks;
using DefectListDomain.CreatingReports;
using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.DefectList.ViewModels;
using DefectListWpfControl.DefectList.Views;
using DefectListWpfControl.ViewModelImplement;

namespace DefectListWpfControl.DefectList.Commands.BomHeaderCommands
{
    public class OpenChangesFinalDecisionReportFormCommand : AsyncCommandBase
    {
        private readonly BomItemsStore _bomItemsStore;
        private readonly ProductsStore _productsStore;
        private readonly IChangesFinalDecisionReport _changesFinalDecisionReport;
        private readonly string _userName;

        public OpenChangesFinalDecisionReportFormCommand(
            BomItemsStore bomItemsStore,
            ProductsStore productsStore,
            IChangesFinalDecisionReport changesFinalDecisionReport,
            string userName)
        {
            _bomItemsStore = bomItemsStore;
            _productsStore = productsStore;
            _changesFinalDecisionReport = changesFinalDecisionReport;
            _userName = userName;
        }

        public override async Task ExecuteAsync(object parameter = null)
        {
            var vm = new ChangesFinalDecisionReportViewModel(_bomItemsStore, _productsStore, _changesFinalDecisionReport, _userName);
            var form = new ChangesFinalDecisionReportWindow() { DataContext = vm };
            form.ShowDialog();
        }
    }
}