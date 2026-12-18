using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using DefectListDomain.CreatingReports;
using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.DefectList.ViewModels;
using DefectListWpfControl.ViewModelImplement;

namespace DefectListWpfControl.DefectList.Commands.ReportCommands
{
    public class AdditionalMaterialsReportCommand : AsyncCommandBase
    {
        private readonly DefectListItemViewModel _bomItemViewModel;
        private readonly BomItemsStore _bomItemsStore;
        private readonly IAuxiliaryMaterialsReport _auxiliaryMaterialsReport;

        public AdditionalMaterialsReportCommand(
            DefectListItemViewModel bomItemViewModel,
            BomItemsStore bomItemsStore,
            IAuxiliaryMaterialsReport auxiliaryMaterialsReport)
        {
            _bomItemViewModel = bomItemViewModel;
            _bomItemsStore = bomItemsStore;
            _auxiliaryMaterialsReport = auxiliaryMaterialsReport;
        }

        public override async Task ExecuteAsync(object parameter = null)
        {
            try
            {
                var bomItems = (await _bomItemsStore.GetBomItemIsShowedView(_bomItemViewModel.BomHeader.BomId)).ToList();

                var isReportCreated = await _auxiliaryMaterialsReport.CreateAsync(_bomItemViewModel.BomHeader, bomItems, _bomItemViewModel.UserIdentity.Name);

                if (isReportCreated)
                    MessageBox.Show("Отчет сформирован.");
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }
    }
}