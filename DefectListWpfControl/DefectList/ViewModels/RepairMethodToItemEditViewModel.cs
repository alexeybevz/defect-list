using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using DefectListDomain.Exceptions;
using DefectListDomain.Models;
using System.Windows.Input;
using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.DefectList.Views;
using DefectListWpfControl.ViewModelImplement;

namespace DefectListWpfControl.DefectList.ViewModels
{
    public class RepairMethodToItemEditViewModel : ViewModel
    {
        private readonly ProductsStore _productsStore;
        private readonly RootItemsStore _rootItemsStore;
        private readonly RepairMethodStore _repairMethodStore;
        private readonly RepairMethodToItemStore _repairMethodToItemStore;
        private readonly ChoiceProductViewModel _parentProductViewModel;
        private readonly ChoiceProductViewModel _childProductViewModel;
        private readonly ChoiceProductWindow _parentProductWindow;
        private readonly ChoiceProductWindow _childProductWindow;
        private System.Windows.Window _productWindowOwner;
        private bool _isDisposing;

        public string ParentDetal { get; set; }
        public string ChildDetal { get; set; }
        public bool IsEditMode { get; }
        public string Title => IsEditMode
            ? "Редактирование привязки рекомендации РКД к ДСЕ"
            : "Создание привязки рекомендации РКД к ДСЕ";

        public int SelectedRepairMethodId { get; set; }
        public ObservableCollection<DefectListDomain.Models.RepairMethod> RepairMethodOptions { get; } = new ObservableCollection<DefectListDomain.Models.RepairMethod>();

        public ObservableCollection<RootItemCheckedViewModel> RootItems { get; } = new ObservableCollection<RootItemCheckedViewModel>();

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

        public ICommand OpenChooseParentProductCommand { get; }
        public ICommand OpenChooseChildProductCommand { get; }
        public ICommand SaveCommand { get; }

        public event Action Saved;

        private readonly List<DefectListDomain.Models.RepairMethodToItem> _itemsToReplace;

        public RepairMethodToItemEditViewModel(ProductsStore productsStore, RootItemsStore rootItemsStore, RepairMethodStore repairMethodStore, RepairMethodToItemStore repairMethodToItemStore, DefectListDomain.Models.RepairMethodToItem existing = null)
        {
            _productsStore = productsStore;
            _rootItemsStore = rootItemsStore;
            _repairMethodStore = repairMethodStore;
            _repairMethodToItemStore = repairMethodToItemStore;
            _itemsToReplace = new List<DefectListDomain.Models.RepairMethodToItem>();
            IsEditMode = existing != null;
            _parentProductViewModel = ChoiceProductViewModel.CreateForLoadedProducts(_productsStore);
            _childProductViewModel = ChoiceProductViewModel.CreateForLoadedProducts(_productsStore);
            _parentProductViewModel.ProductSelected += SelectParentProduct;
            _childProductViewModel.ProductSelected += SelectChildProduct;
            _parentProductWindow = new ChoiceProductWindow(_parentProductViewModel);
            _childProductWindow = new ChoiceProductWindow(_childProductViewModel);
            _parentProductWindow.Closing += OnProductWindowClosing;
            _childProductWindow.Closing += OnProductWindowClosing;

            if (existing != null)
            {
                ParentDetal = existing.ParentItem;
                ChildDetal = existing.ChildItem;
                SelectedRepairMethodId = existing.RepairMethodId;
                _itemsToReplace.AddRange(_repairMethodToItemStore.Items.Where(item =>
                    item.ParentItem == existing.ParentItem &&
                    item.ChildItem == existing.ChildItem &&
                    item.RepairMethodId == existing.RepairMethodId));
            }

            OpenChooseParentProductCommand = new DelegateCommand(_ => OpenChooseParent());
            OpenChooseChildProductCommand = new DelegateCommand(_ => OpenChooseChild());
            SaveCommand = new DelegateCommand(_ => OnSave());

            foreach (var item in _repairMethodStore.Items)
            {
                RepairMethodOptions.Add(item);
            }

            foreach (var rootItem in _rootItemsStore.RootItems)
            {
                RootItems.Add(new RootItemCheckedViewModel
                {
                    RootItem = rootItem,
                    IsChecked = _itemsToReplace.Any(item => item.RootItemId == rootItem.Id)
                });
            }

            NotifyPropertyChanged(nameof(RepairMethodOptions));
            NotifyPropertyChanged(nameof(SelectedRepairMethodId));
            NotifyPropertyChanged(nameof(RootItems));
            NotifyPropertyChanged(nameof(Title));
        }

        private void OpenChooseParent()
        {
            ShowProductWindow(_parentProductWindow, _parentProductViewModel);
        }

        private void OpenChooseChild()
        {
            ShowProductWindow(_childProductWindow, _childProductViewModel);
        }

        private void ShowProductWindow(ChoiceProductWindow window, ChoiceProductViewModel viewModel)
        {
            if (window.IsVisible)
                return;

            viewModel.ResetSelection();
            _productWindowOwner = System.Windows.Application.Current.Windows
                .OfType<System.Windows.Window>()
                .FirstOrDefault(candidate => candidate.IsActive);
            window.Owner = _productWindowOwner;
            if (_productWindowOwner != null)
            {
                _productWindowOwner.IsEnabled = false;
            }

            window.Show();
            window.Activate();
        }

        private void SelectParentProduct(DefectListDomain.Dtos.ProductDto product)
        {
            ParentDetal = product?.Name;
            NotifyPropertyChanged(nameof(ParentDetal));
            HideProductWindow(_parentProductWindow);
        }

        private void SelectChildProduct(DefectListDomain.Dtos.ProductDto product)
        {
            ChildDetal = product?.Name;
            NotifyPropertyChanged(nameof(ChildDetal));
            HideProductWindow(_childProductWindow);
        }

        private void OnProductWindowClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (_isDisposing)
                return;

            e.Cancel = true;
            HideProductWindow((ChoiceProductWindow)sender);
        }

        private void HideProductWindow(ChoiceProductWindow window)
        {
            window.Hide();
            if (_productWindowOwner != null)
            {
                _productWindowOwner.IsEnabled = true;
                _productWindowOwner.Activate();
                _productWindowOwner = null;
            }
        }

        protected override void ExecuteDispose()
        {
            _isDisposing = true;
            _parentProductViewModel.ProductSelected -= SelectParentProduct;
            _childProductViewModel.ProductSelected -= SelectChildProduct;
            if (_productWindowOwner != null)
            {
                _productWindowOwner.IsEnabled = true;
                _productWindowOwner = null;
            }
            CloseProductWindow(_parentProductWindow);
            CloseProductWindow(_childProductWindow);
        }

        private static void CloseProductWindow(ChoiceProductWindow window)
        {
            if (window.IsLoaded)
            {
                window.Owner = null;
                window.Close();
            }
        }

        private async void OnSave()
        {
            ErrorMessage = null;
            try
            {
                var selectedRootItems = RootItems.Where(rootItem => rootItem.IsChecked).ToList();
                if (selectedRootItems.Count == 0)
                {
                    ErrorMessage = "Необходимо отметить хотя бы одно ремонтное изделие.";
                    return;
                }

                if (string.IsNullOrWhiteSpace(ParentDetal) ||
                    string.IsNullOrWhiteSpace(ChildDetal) ||
                    !RepairMethodOptions.Any(method => method.Id == SelectedRepairMethodId))
                {
                    ErrorMessage = "Необходимо выбрать сборочную единицу, ДСЕ и рекомендацию РКД.";
                    return;
                }

                var items = selectedRootItems.Select(rootItem =>
                    new DefectListDomain.Models.RepairMethodToItem
                    {
                        RootItemId = rootItem.RootItem.Id,
                        ParentItem = ParentDetal,
                        ChildItem = ChildDetal,
                        RepairMethodId = SelectedRepairMethodId
                    }).ToList();

                var existingIds = _itemsToReplace.Select(item => item.Id).ToArray();
                var duplicate = items.FirstOrDefault(item =>
                    _repairMethodToItemStore.Items.Any(existingItem =>
                        !existingIds.Contains(existingItem.Id) &&
                        existingItem.RootItemId == item.RootItemId &&
                        existingItem.ParentItem == item.ParentItem &&
                        existingItem.ChildItem == item.ChildItem));
                if (duplicate != null)
                {
                    var rootItemName = RootItems.First(rootItem => rootItem.RootItem.Id == duplicate.RootItemId).RootItem.Izdel;
                    ErrorMessage = $"Для ремонтного изделия «{rootItemName}», сборочной единицы «{duplicate.ParentItem}» и ДСЕ «{duplicate.ChildItem}» такая привязка уже существует.";
                    return;
                }

                await _repairMethodToItemStore.ReplaceAsync(existingIds, items);

                Saved?.Invoke();
            }
            catch (UniqueConstraintViolationException ex)
            {
                ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка при сохранении привязки: {ex.Message}";
            }
        }
    }
}
