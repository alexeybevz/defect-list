using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Data;
using DefectListDomain.Dtos;
using DefectListDomain.Models;
using DefectListWpfControl.DefectList.Commands.MeasurementMapDictionaryCommands;
using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.DefectList.Views;
using DefectListWpfControl.ViewModelImplement;
using ReporterDomain.Auth;

namespace DefectListWpfControl.DefectList.ViewModels
{
    public class MeasurementMapDictionaryListViewModel : ViewModel
    {
        private readonly MeasurementMapDictionaryStore _store;
        private readonly LookupStore _possibleDefectStore;
        private readonly LookupStore _nominalValueStore;
        private readonly LookupStore _repairMethodStore;
        private readonly LookupStore _requirementStore;
        private readonly ProductsStore _productsStore;

        private readonly ObservableCollection<MeasurementMapDictionaryViewModel> _items;
        private readonly Dictionary<string, string> _columnFilters = new Dictionary<string, string>();
        private IReadOnlyList<ProductDto> _products;

        public CustomIdentity User { get; }
        public LoadingStateViewModel LoadingStateViewModel { get; } = new LoadingStateViewModel();
        public ProductsStore ProductsStore => _productsStore;

        // --- Список справочников ---

        public ICollectionView ItemsView { get; }

        private MeasurementMapDictionaryViewModel _selectedDictionary;
        public MeasurementMapDictionaryViewModel SelectedDictionary
        {
            get { return _selectedDictionary; }
            set
            {
                _selectedDictionary = value;
                NotifyPropertyChanged(nameof(SelectedDictionary));
                ArchiveDictionaryCommand.OnCanExecuteChanged();
                CreateVersionCommand.OnCanExecuteChanged();
                OpenItemsCommand.OnCanExecuteChanged();
                EditDictionaryCommand.OnCanExecuteChanged();
            }
        }

        // --- Фильтр ---

        public void SetColumnFilter(string columnName, string filterText)
        {
            if (string.IsNullOrWhiteSpace(columnName))
                return;

            if (string.IsNullOrWhiteSpace(filterText))
                _columnFilters.Remove(columnName);
            else
                _columnFilters[columnName] = filterText.Trim();

            ItemsView.Refresh();
        }

        private bool _showArchived;
        public bool ShowArchived
        {
            get { return _showArchived; }
            set
            {
                _showArchived = value;
                NotifyPropertyChanged(nameof(ShowArchived));
                ItemsView.Refresh();
            }
        }

        public ObservableCollection<MeasurementsMapTypeForm> TypeForms { get; }

        // --- Команды справочника ---

        public AsyncCommandBase LoadDictionariesCommand { get; }
        public AsyncCommandBase OpenCreateDictionaryCommand { get; }
        public AsyncCommandBase ArchiveDictionaryCommand { get; }
        public AsyncCommandBase CreateVersionCommand { get; }
        public AsyncCommandBase OpenItemsCommand { get; }
        public AsyncCommandBase EditDictionaryCommand { get; }

        // --- Команды открытия lookup-справочников ---

        public DelegateCommand OpenPossibleDefectsCommand { get; }
        public DelegateCommand OpenNominalValuesCommand { get; }
        public DelegateCommand OpenRepairMethodsCommand { get; }
        public DelegateCommand OpenRequirementsCommand { get; }

        // Событие → code-behind открывает MeasurementMapDictionaryItemsWindow
        public event Action<int> OpenItemsRequested;
        public event Action<int> OpenDictionaryEditRequested;
        public event Action OpenDictionaryCreateRequested;

        // Событие → code-behind открывает LookupDictionaryWindow для нужного Store
        public event Action<LookupStore> OpenLookupRequested;

        public MeasurementMapDictionaryListViewModel(
            MeasurementMapDictionaryStore store,
            LookupStore possibleDefectStore,
            LookupStore nominalValueStore,
            LookupStore repairMethodStore,
            LookupStore requirementStore,
            ProductsStore productsStore,
            IReadOnlyList<MeasurementsMapTypeForm> typeForms)
        {
            _store = store;
            _possibleDefectStore = possibleDefectStore;
            _nominalValueStore = nominalValueStore;
            _repairMethodStore = repairMethodStore;
            _requirementStore = requirementStore;
            _productsStore = productsStore;
            User = Thread.CurrentPrincipal.Identity as CustomIdentity;

            _items = new ObservableCollection<MeasurementMapDictionaryViewModel>();
            ItemsView = CollectionViewSource.GetDefaultView(_items);
            ItemsView.Filter = OnFilter;
            ItemsView.SortDescriptions.Add(new SortDescription(
                nameof(MeasurementMapDictionaryViewModel.Code_LSF82), ListSortDirection.Ascending));
            ItemsView.SortDescriptions.Add(new SortDescription(
                nameof(MeasurementMapDictionaryViewModel.Version), ListSortDirection.Descending));

            TypeForms = new ObservableCollection<MeasurementsMapTypeForm>(typeForms);
            _products = new List<ProductDto>();
            // Команды справочника
            LoadDictionariesCommand = new LoadMeasurementMapDictionaryListCommand(LoadingStateViewModel, _store);
            OpenCreateDictionaryCommand = new OpenCreateMeasurementMapDictionaryCommand(this);
            ArchiveDictionaryCommand = new ArchiveMeasurementMapDictionaryCommand(LoadingStateViewModel, _store, this);
            CreateVersionCommand = new CreateMeasurementMapDictionaryVersionCommand(LoadingStateViewModel, _store, this);
            OpenItemsCommand = new OpenMeasurementMapDictionaryItemsCommand(this);
            EditDictionaryCommand = new OpenEditMeasurementMapDictionaryCommand(this);

            // Команды открытия lookup-окон — DelegateCommand, т.к. логика тривиальная:
            // просто пробросить нужный Store в событие
            OpenPossibleDefectsCommand = new DelegateCommand(_ => OpenLookupRequested?.Invoke(_possibleDefectStore));
            OpenNominalValuesCommand = new DelegateCommand(_ => OpenLookupRequested?.Invoke(_nominalValueStore));
            OpenRepairMethodsCommand = new DelegateCommand(_ => OpenLookupRequested?.Invoke(_repairMethodStore));
            OpenRequirementsCommand = new DelegateCommand(_ => OpenLookupRequested?.Invoke(_requirementStore));

            _store.DictionariesLoaded += OnDictionariesLoaded;
            _store.DictionaryCreated += _ => OnDictionariesLoaded();
            _store.DictionaryCopied += _ => OnDictionariesLoaded();
            _store.DictionaryArchived += _ => OnDictionariesLoaded();
            _store.DictionaryVersionCreated += _ => OnDictionariesLoaded();

            LoadDictionariesCommand.Execute(null);
        }

        internal void RequestOpenItems(int dictionaryId)
        {
            OpenItemsRequested?.Invoke(dictionaryId);
        }

        internal void RequestOpenDictionaryEdit(int dictionaryId)
        {
            OpenDictionaryEditRequested?.Invoke(dictionaryId);
        }

        internal void RequestOpenDictionaryCreate()
        {
            OpenDictionaryCreateRequested?.Invoke();
        }

        // Строит ViewModel для формы строк конкретного справочника.
        // Вызывается из code-behind при открытии MeasurementMapDictionaryItemsWindow.
        public MeasurementMapDictionaryItemsViewModel BuildItemsViewModel(int dictionaryId)
        {
            return new MeasurementMapDictionaryItemsViewModel(
                dictionaryId,
                _store,
                _possibleDefectStore,
                _nominalValueStore,
                _repairMethodStore,
                _requirementStore);
        }

        public async Task<MeasurementMapDictionaryEditViewModel> BuildDictionaryEditViewModel(int dictionaryId)
        {
            var dictionary = _store.Dictionaries.FirstOrDefault(item => item.Id == dictionaryId);
            if (dictionary == null || !dictionary.IsActive)
                return null;

            if (!_products.Any())
                _products = (await _productsStore.GetAllDesignSpecifications()).ToList();

            var product = _products.FirstOrDefault(item => item.CodeLsf82 == dictionary.Code_LSF82);
            return new MeasurementMapDictionaryEditViewModel(
                dictionary,
                TypeForms.ToList(),
                _store.RootItems,
                _store,
                product?.Name);
        }

        public MeasurementMapDictionaryEditViewModel BuildDictionaryCreateViewModel()
        {
            return new MeasurementMapDictionaryEditViewModel(null, TypeForms.ToList(), _store.RootItems, _store);
        }

        private async void OnDictionariesLoaded()
        {
            var selectedDictionaryId = _selectedDictionary?.Id;
            _items.Clear();
            foreach (var d in _store.Dictionaries)
                _items.Add(new MeasurementMapDictionaryViewModel(d));
            _selectedDictionary = _items.FirstOrDefault(item => item.Id == selectedDictionaryId);
            NotifyPropertyChanged(nameof(SelectedDictionary));
            ArchiveDictionaryCommand?.OnCanExecuteChanged();
            CreateVersionCommand?.OnCanExecuteChanged();
            OpenItemsCommand?.OnCanExecuteChanged();
            EditDictionaryCommand?.OnCanExecuteChanged();
            ItemsView.Refresh();

            // Асинхронная подгрузка обозначения ДСЕ по CodeLSF82
            await Task.Run(async () =>
            {
                if (!_products.Any())
                    _products = (await _productsStore.GetAllDesignSpecifications()).ToList();

                var dict = _products
                    .GroupBy(k => k.CodeLsf82)
                    .ToDictionary(k => k.Key, v => v.FirstOrDefault());

                foreach (var vm in _items)
                {
                    ProductDto p;
                    if (dict.TryGetValue(vm.Code_LSF82, out p))
                        vm.Detal = p.Name;
                }
            });
            ItemsView.Refresh();
        }

        private bool OnFilter(object obj)
        {
            var d = obj as MeasurementMapDictionaryViewModel;
            if (d == null) return false;
            if (!ShowArchived && !d.IsActive) return false;
            return _columnFilters.All(filter => d.MatchesFilter(filter.Key, filter.Value));
        }

        protected override void ExecuteDispose()
        {
            _store.DictionariesLoaded -= OnDictionariesLoaded;
            _store.DictionaryCreated -= _ => OnDictionariesLoaded();
            _store.DictionaryCopied -= _ => OnDictionariesLoaded();
            _store.DictionaryArchived -= _ => OnDictionariesLoaded();
            _store.DictionaryVersionCreated -= _ => OnDictionariesLoaded();
        }

    }
}
