using System.Threading.Tasks;
using DefectListWpfControl.DefectList.ViewModels;
using DefectListWpfControl.ViewModelImplement;

namespace DefectListWpfControl.DefectList.Commands.MeasurementMapDictionaryCommands
{
    public class OpenCreateMeasurementMapDictionaryCommand : AsyncCommandBase
    {
        private readonly MeasurementMapDictionaryListViewModel _vm;

        public OpenCreateMeasurementMapDictionaryCommand(MeasurementMapDictionaryListViewModel vm)
        {
            _vm = vm;
        }

        public override Task ExecuteAsync(object parameter = null)
        {
            _vm.RequestOpenDictionaryCreate();
            return Task.CompletedTask;
        }
    }
}