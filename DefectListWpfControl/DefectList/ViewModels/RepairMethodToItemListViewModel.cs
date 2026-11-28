using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Data;
using System.Windows.Input;
using DefectListWpfControl.ViewModelImplement;
using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.DefectList.Views;
using System.ComponentModel;

namespace DefectListWpfControl.DefectList.ViewModels
{
    public class RepairMethodToItemListViewModel : ViewModel
    {
        private readonly ObservableCollection<RepairMethodToItemViewModel> _items;
        public ICollectionView ItemsView { get; }

        private RepairMethodToItemViewModel _selectedItem;
        public RepairMethodToItemViewModel SelectedItem
        {
            get { return _selectedItem; }
            set
            {
                _selectedItem = value;
                NotifyPropertyChanged(nameof(SelectedItem));
                (EditCommand as DelegateCommand)?.RaiseCanExecuteChanged();
                (DeleteCommand as DelegateCommand)?.RaiseCanExecuteChanged();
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
                (EditCommand as DelegateCommand)?.RaiseCanExecuteChanged();
                (DeleteCommand as DelegateCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand CreateCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        private readonly RepairMethodToItemStore _store;
        private readonly RepairMethodStore _repairMethodStore;
        private readonly ProductsStore _productsStore;
        private readonly RootItemsStore _rootItemsStore;

        public RepairMethodToItemListViewModel(RepairMethodToItemStore store, RepairMethodStore repairMethodStore, ProductsStore productsStore, RootItemsStore rootItemsStore)
        {
            _store = store;
            _repairMethodStore = repairMethodStore;
            _productsStore = productsStore;
            _rootItemsStore = rootItemsStore;

            _items = new ObservableCollection<RepairMethodToItemViewModel>();
            ItemsView = CollectionViewSource.GetDefaultView(_items);

            CreateCommand = new DelegateCommand(p => OpenCreate(), p => !IsLoading && _productsStore.HasLoadedDesignSpecifications);
            EditCommand = new DelegateCommand(p => OpenEdit(), p => !IsLoading && _productsStore.HasLoadedDesignSpecifications && SelectedItem != null);
            DeleteCommand = new DelegateCommand(p => Delete(), p => !IsLoading && SelectedItem != null);

            _store.ItemsLoaded += Refresh;
            _store.ItemAdded += item => _items.Insert(0, Map(item));
            _store.ItemDeleted += id => { var it = _items.FirstOrDefault(x => x.Id == id); if (it != null) _items.Remove(it); };

            LoadAsync();
        }

        private void Refresh()
        {
            _items.Clear();
            foreach (var item in _store.Items)
                _items.Add(Map(item));
        }

        private RepairMethodToItemViewModel Map(DefectListDomain.Models.RepairMethodToItem item)
        {
            return new RepairMethodToItemViewModel
            {
                Id = item.Id,
                RootItemId = item.RootItemId,
                RootItemName = _rootItemsStore.RootItems.FirstOrDefault(x => x.Id == item.RootItemId)?.Izdel,
                ParentItem = item.ParentItem,
                ChildItem = item.ChildItem,
                RepairMethodId = item.RepairMethodId,
                RepairMethodName = _repairMethodStore.Items.FirstOrDefault(x => x.Id == item.RepairMethodId)?.Name,
                CreateDate = item.CreateDate
            };
        }

        private void OpenCreate()
        {
            var vm = new RepairMethodToItemEditViewModel(_productsStore, _rootItemsStore, _repairMethodStore, _store);
            var window = CreateEditWindow(vm);
            vm.Saved += () => window.Close();
            window.Closed += (sender, args) => vm.Dispose();
            window.ShowDialog();
        }

        private void OpenEdit()
        {
            if (SelectedItem == null)
                return;
            var domainItem = _store.Items.FirstOrDefault(x => x.Id == SelectedItem.Id);
            var vm = new RepairMethodToItemEditViewModel(_productsStore, _rootItemsStore, _repairMethodStore, _store, domainItem);

            var window = CreateEditWindow(vm);
            vm.Saved += () => window.Close();
            window.Closed += (sender, args) => vm.Dispose();
            window.ShowDialog();
        }

        private static RepairMethodToItemEditWindow CreateEditWindow(RepairMethodToItemEditViewModel viewModel)
        {
            return new RepairMethodToItemEditWindow
            {
                DataContext = viewModel,
                Owner = System.Windows.Application.Current.Windows
                    .OfType<System.Windows.Window>()
                    .FirstOrDefault(candidate => candidate.IsActive)
            };
        }

        private async void LoadAsync()
        {
            ErrorMessage = null;
            IsLoading = true;
            try
            {
                await System.Threading.Tasks.Task.WhenAll(
                    _store.LoadAsync(),
                    _rootItemsStore.Load(),
                    _repairMethodStore.LoadAsync(),
                    _productsStore.GetAllDesignSpecifications(useCache: true));
                Refresh();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка при загрузке привязок: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async void Delete()
        {
            ErrorMessage = null;
            if (SelectedItem == null)
                return;
            var res = System.Windows.MessageBox.Show("Удалить привязку?", "Подтвердите удаление", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question);
            if (res != System.Windows.MessageBoxResult.Yes) return;

            try
            {
                var selectedId = SelectedItem.Id;
                await _store.DeleteAsync(selectedId);
                SelectedItem = null;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка при удалении привязки: {ex.Message}";
            }
        }
    }
}
