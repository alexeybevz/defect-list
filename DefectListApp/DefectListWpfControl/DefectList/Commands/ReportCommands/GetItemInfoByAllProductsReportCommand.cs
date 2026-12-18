using System;
using System.Linq;
using System.Windows;
using DefectListBusinessLogic.Services;
using DefectListDomain.CreatingReports;
using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.DefectList.ViewModels;
using DefectListWpfControl.DefectList.Views;
using DefectListWpfControl.ViewModelImplement;

namespace DefectListWpfControl.DefectList.Commands.ReportCommands
{
    public class GetItemInfoByAllProductsReportCommand : CommandBase
    {
        private readonly BomHeadersStore _bomHeadersStore;
        private readonly BomItemsStore _bomItemsStore;
        private readonly ProductsStore _productsStore;
        private readonly IGetItemInfoByAllProductsReport _getItemInfoByAllProductsReport;
        private readonly string _userName;

        public GetItemInfoByAllProductsReportCommand(
            BomHeadersStore bomHeadersStore,
            BomItemsStore bomItemsStore,
            ProductsStore productsStore,
            IGetItemInfoByAllProductsReport getItemInfoByAllProductsReport,
            string userName)
        {
            _bomHeadersStore = bomHeadersStore;
            _bomItemsStore = bomItemsStore;
            _productsStore = productsStore;
            _getItemInfoByAllProductsReport = getItemInfoByAllProductsReport;
            _userName = userName;
        }

        public override void Execute(object parameter = null)
        {
            var selectNewItemWindow = new SelectItemWindow(_productsStore, false);
            var viewModel = ((SelectItemViewModel)selectNewItemWindow.DataContext);
            viewModel.NewBomItemSelected += async (newBomItem, product) =>
            {
                try
                {
                    if (product == null)
                        product = await _productsStore.GetProductByDetals(SpecifKeyCreator.CreateKey(newBomItem.Detal));
                    if (product == null)
                        throw new ArgumentException($"Указанная номенклатура '{newBomItem.Detal}' не найдена в классификаторе");

                    var bomHeaders = _bomHeadersStore.BomHeaders;
                    var bomItems = (await _bomItemsStore.GetBomItemsByProductId(product.Id)).ToList();

                    if (!bomItems.Any())
                    {
                        MessageBox.Show("Указанная номенклатура не найдена в дефектовочных ведомостях");
                        return;
                    }

                    var isReportCreated = await _getItemInfoByAllProductsReport.CreateAsync(bomHeaders, bomItems, _userName);

                    if (isReportCreated)
                        MessageBox.Show("Отчет сформирован.");
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message);
                }
            };

            selectNewItemWindow.ShowDialog();
        }
    }
}