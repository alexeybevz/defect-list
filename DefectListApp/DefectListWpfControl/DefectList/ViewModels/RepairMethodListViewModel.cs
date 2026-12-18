using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Data;
using System.Windows.Input;
using DefectListDomain.Models;
using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.ViewModelImplement;

namespace DefectListWpfControl.DefectList.ViewModels
{
    public class RepairMethodListViewModel : ViewModel
    {
        private readonly ObservableCollection<RepairMethod> _items;
        public object ItemsView { get; }

        private string _newRepairMethodName;
        public string NewRepairMethodName
        {
            get { return _newRepairMethodName; }
            set
            {
                _newRepairMethodName = value;
                NotifyPropertyChanged(nameof(NewRepairMethodName));
            }
        }

        private string _errorMessage;
        public string ErrorMessage
        {
            get { return _errorMessage; }
            private set
            {
                _errorMessage = value;
                NotifyPropertyChanged(nameof(ErrorMessage));
                NotifyPropertyChanged(nameof(HasErrorMessage));
            }
        }

        public bool HasErrorMessage => !string.IsNullOrWhiteSpace(ErrorMessage);

        private bool _isLoading;
        public bool IsLoading
        {
            get { return _isLoading; }
            private set
            {
                _isLoading = value;
                NotifyPropertyChanged(nameof(IsLoading));
                (CreateCommand as DelegateCommand)?.RaiseCanExecuteChanged();
                (DeleteCommand as DelegateCommand)?.RaiseCanExecuteChanged();
            }
        }

        private RepairMethod _selectedItem;
        public RepairMethod SelectedItem
        {
            get { return _selectedItem; }
            set
            {
                _selectedItem = value;
                NotifyPropertyChanged(nameof(SelectedItem));
                (DeleteCommand as DelegateCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand CreateCommand { get; }
        public ICommand DeleteCommand { get; }

        private readonly RepairMethodStore _store;

        public RepairMethodListViewModel(RepairMethodStore store)
        {
            _store = store;
            _items = new ObservableCollection<RepairMethod>();
            ItemsView = CollectionViewSource.GetDefaultView(_items);

            CreateCommand = new DelegateCommand(_ => CreateAsync(), _ => !IsLoading);
            DeleteCommand = new DelegateCommand(_ => Delete(), _ => !IsLoading && SelectedItem != null);

            _store.ItemsLoaded += Refresh;
            _store.ItemAdded += item => { _items.Insert(0, item); };
            _store.ItemDeleted += id => { var it = _items.FirstOrDefault(x => x.Id == id); if (it != null) _items.Remove(it); };

            LoadAsync();
        }

        private void Refresh()
        {
            _items.Clear();
            foreach (var item in _store.Items)
                _items.Add(item);
            NotifyPropertyChanged(nameof(ItemsView));
        }

        private async void LoadAsync()
        {
            ErrorMessage = null;
            IsLoading = true;
            try
            {
                await _store.LoadAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка при загрузке рекомендаций: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async void CreateAsync()
        {
            ErrorMessage = null;
            var name = NewRepairMethodName?.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                ErrorMessage = "Введите наименование рекомендации.";
                return;
            }

            try
            {
                await _store.CreateAsync(name);
                NewRepairMethodName = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка при сохранении рекомендации: {ex.Message}";
            }
        }

        private async void Delete()
        {
            ErrorMessage = null;
            if (SelectedItem == null)
                return;

            var res = System.Windows.MessageBox.Show("Удалить рекомендацию?", "Подтвердите удаление", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question);
            if (res != System.Windows.MessageBoxResult.Yes)
                return;

            try
            {
                var selectedId = SelectedItem.Id;
                await _store.DeleteAsync(selectedId);
                SelectedItem = null;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка при удалении рекомендации: {ex.Message}";
            }
        }
    }
}
