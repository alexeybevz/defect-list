using System;
using System.Threading.Tasks;
using System.Linq;
using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.DefectList.ViewModels;
using DefectListWpfControl.ViewModelImplement;

namespace DefectListWpfControl.DefectList.Commands.MeasurementMapDictionaryCommands
{
    public class CreateMeasurementMapDictionaryCommand : AsyncCommandBase
    {
        private readonly LoadingStateViewModel _loadingState;
        private readonly MeasurementMapDictionaryStore _store;
        private readonly MeasurementMapDictionaryEditViewModel _vm;

        public CreateMeasurementMapDictionaryCommand(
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
                 return _vm.IsCreateMode
                     && _vm.CodeLsf82 > 0
                     && _vm.SelectedFormId > 0
                     && !string.IsNullOrWhiteSpace(_vm.Name)
                     && _vm.RootItems.Any(item => item.IsChecked);
        }

        public override async Task ExecuteAsync(object parameter = null)
        {
            await _loadingState.ExecuteWithLoadingAsync(async () =>
            {
                var dictionary = _vm.CreateNewDictionary();
                var selectedRootItems = _vm.GetSelectedRootItems();

                if (_vm.CopyMeasurementMapDictionaryId.HasValue)
                    await _store.CopyAsync(_vm.CopyMeasurementMapDictionaryId.Value, dictionary, selectedRootItems, _vm.User?.Name);
                else
                    await _store.CreateAsync(dictionary, selectedRootItems, _vm.User?.Name);

                await _store.LoadAllAsync();
                _vm.SavedCallback?.Invoke();
            });
        }
    }
}