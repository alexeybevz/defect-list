using System;
using System.Windows;
using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.DefectList.ViewModels;
using DefectListWpfControl.ViewModelImplement;

namespace DefectListWpfControl.DefectList.Commands.BomHeaderCommands
{
    public class DoubleClickBomHeaderCommand : CommandBase
    {
        private readonly DefectListItemWindowManager _windowManager;
        private readonly BomHeaderViewModel _bomHeaderViewModel;

        public DoubleClickBomHeaderCommand(DefectListItemWindowManager windowManager, BomHeaderViewModel bomHeaderViewModel)
        {
            _windowManager = windowManager;
            _bomHeaderViewModel = bomHeaderViewModel;
        }

        public override void Execute(object parameter = null)
        {
            if (_bomHeaderViewModel == null)
                return;

            if (_bomHeaderViewModel.TotalRowsCount == 0)
            {
                MessageBox.Show($"Не загружен состав ремонтного изделия по заказу '{_bomHeaderViewModel.Orders}'. \n\n" +
                                "Для загрузки состава в меню нажмите 'Действие' -> 'Загрузить состав в дефектовочную ведомость'.", "", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                _windowManager.Open(_bomHeaderViewModel.BomHeader);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}