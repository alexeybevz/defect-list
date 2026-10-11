using System.Linq;
using System.Threading.Tasks;
using DefectListDomain.Models;
using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.DefectList.ViewModels;
using DefectListWpfControl.ViewModelImplement;

namespace DefectListWpfControl.DefectList.Commands.MeasurementMapDictionaryCommands
{
    public class SaveMeasurementMapDictionaryCommand : AsyncCommandBase
    {
        private readonly LoadingStateViewModel _loadingState;
        private readonly MeasurementMapDictionaryStore _store;
        private readonly MeasurementMapDictionaryEditViewModel _vm;

        public SaveMeasurementMapDictionaryCommand(
            LoadingStateViewModel loadingState,
            MeasurementMapDictionaryStore store,
            MeasurementMapDictionaryEditViewModel vm)
        {
            _loadingState = loadingState;
            _store = store;
            _vm = vm;
        }

        public override bool CanExecute(object parameter = null)
        {
            return !string.IsNullOrWhiteSpace(_vm.Name)
                   && _vm.SelectedFormId > 0
                   && _vm.RootItems.Any(item => item.IsChecked);
        }

        public override async Task ExecuteAsync(object parameter = null)
        {
            var dictionary = _vm.CreateUpdatedDictionary();
            var rootItems = _vm.RootItems
                .Where(item => item.IsChecked)
                .Select(item => item.RootItem)
                .ToList();

            await _loadingState.ExecuteWithLoadingAsync(async () =>
            {
                await _store.UpdateAsync(dictionary, rootItems, _vm.User?.Name);
                _vm.SavedCallback?.Invoke();
            });
        }
    }
}