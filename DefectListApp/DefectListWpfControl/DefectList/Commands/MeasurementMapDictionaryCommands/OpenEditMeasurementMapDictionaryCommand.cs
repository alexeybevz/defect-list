using System.Threading.Tasks;
using DefectListWpfControl.DefectList.ViewModels;
using DefectListWpfControl.ViewModelImplement;

namespace DefectListWpfControl.DefectList.Commands.MeasurementMapDictionaryCommands
{
    public class OpenEditMeasurementMapDictionaryCommand : AsyncCommandBase
    {
        private readonly MeasurementMapDictionaryListViewModel _vm;

        public OpenEditMeasurementMapDictionaryCommand(MeasurementMapDictionaryListViewModel vm)
        {
            _vm = vm;
        }

        public override bool CanExecute(object parameter = null)
        {
            return _vm.SelectedDictionary != null && _vm.SelectedDictionary.IsActive;
        }

        public override Task ExecuteAsync(object parameter = null)
        {
            if (_vm.SelectedDictionary != null)
                _vm.RequestOpenDictionaryEdit(_vm.SelectedDictionary.Id);

            return Task.CompletedTask;
        }
    }
}