using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using DefectListDomain.Dtos;
using DefectListDomain.Models;
using DefectListWpfControl.DefectList.Commands.MeasurementMapDictionaryCommands;
using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.ViewModelImplement;
using ReporterShared.Services.Auth;

namespace DefectListWpfControl.DefectList.ViewModels
{
    public class MeasurementMapDictionaryEditViewModel : ViewModel
    {
        private readonly MeasurementMapDictionary _dictionary;

        public CustomIdentity User { get; }
        public LoadingStateViewModel LoadingStateViewModel { get; } = new LoadingStateViewModel();
        public ObservableCollection<MeasurementsMapTypeForm> TypeForms { get; }
        public ObservableCollection<RootItemSelectionViewModel> RootItems { get; }
        public ObservableCollection<string> SketchFilePaths { get; }
        public AsyncCommandBase CreateCommand { get; }
        public AsyncCommandBase UpdateCommand { get; }
        public AsyncCommandBase PrimaryCommand => IsCreateMode ? CreateCommand : UpdateCommand;
        public DelegateCommand OpenProductPickerCommand { get; }
        public DelegateCommand AddSketchFilePathCommand { get; }
        public DelegateCommand RemoveSketchFilePathCommand { get; }
        public Action SavedCallback { get; set; }

        private readonly bool _isCreateMode;
        public bool IsCreateMode => _isCreateMode;
        public string Title => IsCreateMode ? "Создание шаблона карты измерения" : "Редактирование шаблона карты измерения";
        public string PrimaryButtonText => IsCreateMode ? "Создать" : "Сохранить";
        public int Id => _dictionary?.Id ?? 0;

        private int _codeLsf82;
        public int CodeLsf82
        {
            get { return IsCreateMode ? _codeLsf82 : _dictionary.Code_LSF82; }
            private set
            {
                _codeLsf82 = value;
                NotifyPropertyChanged(nameof(CodeLsf82));
                CreateCommand?.OnCanExecuteChanged();
            }
        }

        private string _detal;
        public string Detal
        {
            get { return _detal; }
            private set { _detal = value; NotifyPropertyChanged(nameof(Detal)); }
        }

        private string _copyMeasurementMapDictionaryIdStr;
        public string CopyMeasurementMapDictionaryIdStr
        {
            get { return _copyMeasurementMapDictionaryIdStr; }
            set
            {
                _copyMeasurementMapDictionaryIdStr = value;
                NotifyPropertyChanged(nameof(CopyMeasurementMapDictionaryIdStr));
                CreateCommand?.OnCanExecuteChanged();
            }
        }
        public int? CopyMeasurementMapDictionaryId
        {
            get
            {
                int id;
                return int.TryParse(CopyMeasurementMapDictionaryIdStr, out id) ? (int?)id : null;
            }
        }

        public event Action OpenProductPickerRequested;

        private string _newSketchFilePath;
        public string NewSketchFilePath
        {
            get { return _newSketchFilePath; }
            set
            {
                _newSketchFilePath = value;
                NotifyPropertyChanged(nameof(NewSketchFilePath));
                AddSketchFilePathCommand?.RaiseCanExecuteChanged();
            }
        }

        private string _selectedSketchFilePath;
        public string SelectedSketchFilePath
        {
            get { return _selectedSketchFilePath; }
            set
            {
                _selectedSketchFilePath = value;
                NotifyPropertyChanged(nameof(SelectedSketchFilePath));
                RemoveSketchFilePathCommand?.RaiseCanExecuteChanged();
            }
        }

        private string _name;
        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                NotifyPropertyChanged(nameof(Name));
                CreateCommand?.OnCanExecuteChanged();
                UpdateCommand?.OnCanExecuteChanged();
            }
        }

        private int _selectedFormId;
        public int SelectedFormId
        {
            get { return _selectedFormId; }
            set
            {
                _selectedFormId = value;
                NotifyPropertyChanged(nameof(SelectedFormId));
                CreateCommand?.OnCanExecuteChanged();
                UpdateCommand?.OnCanExecuteChanged();
            }
        }

        private string _comment;
        public string Comment
        {
            get { return _comment; }
            set { _comment = value; NotifyPropertyChanged(nameof(Comment)); }
        }

        public MeasurementMapDictionaryEditViewModel(
            MeasurementMapDictionary dictionary,
            IReadOnlyList<MeasurementsMapTypeForm> typeForms,
            IReadOnlyList<RootItem> rootItems,
            MeasurementMapDictionaryStore store,
            string productName = null)
        {
            _dictionary = dictionary;
            _isCreateMode = dictionary == null;
            User = Thread.CurrentPrincipal.Identity as CustomIdentity;
            _name = dictionary?.Name;
            _detal = productName;
            _selectedFormId = dictionary?.MeasurementsMapTypeFormId ?? 0;
            _comment = dictionary?.Comment;
            TypeForms = new ObservableCollection<MeasurementsMapTypeForm>(typeForms);
            SketchFilePaths = new ObservableCollection<string>(dictionary?.SketchFilePaths ?? new List<string>());

            var boundRootItemIds = new HashSet<int>((dictionary?.Bindings ?? new List<MeasurementMapDictionaryBinding>())
                .Select(binding => binding.RootItemId));
            RootItems = new ObservableCollection<RootItemSelectionViewModel>(rootItems
                .OrderBy(item => item.Izdel)
                .Select(item => new RootItemSelectionViewModel(item, boundRootItemIds.Contains(item.Id))));

            foreach (var rootItem in RootItems)
                rootItem.PropertyChanged += (_, __) =>
                {
                    CreateCommand?.OnCanExecuteChanged();
                    UpdateCommand?.OnCanExecuteChanged();
                };

            CreateCommand = new CreateMeasurementMapDictionaryCommand(LoadingStateViewModel, store, this);
            UpdateCommand = new SaveMeasurementMapDictionaryCommand(LoadingStateViewModel, store, this);
            OpenProductPickerCommand = new DelegateCommand(_ => OpenProductPickerRequested?.Invoke());
            AddSketchFilePathCommand = new DelegateCommand(_ => AddSketchFilePath(), _ => CanAddSketchFilePath());
            RemoveSketchFilePathCommand = new DelegateCommand(_ => RemoveSketchFilePath(), _ => SelectedSketchFilePath != null);
        }

        private bool CanAddSketchFilePath()
        {
            return !string.IsNullOrWhiteSpace(NewSketchFilePath)
                   && !SketchFilePaths.Contains(NewSketchFilePath.Trim(), StringComparer.OrdinalIgnoreCase);
        }

        private void AddSketchFilePath()
        {
            var path = NewSketchFilePath.Trim();
            if (!File.Exists(path))
            {
                LoadingStateViewModel.ErrorMessage = $"Файл эскиза не найден или недоступен: {path}";
                return;
            }

            LoadingStateViewModel.ErrorMessage = null;
            if (!SketchFilePaths.Contains(path, StringComparer.OrdinalIgnoreCase))
                SketchFilePaths.Add(path);
            NewSketchFilePath = null;
            CreateCommand.OnCanExecuteChanged();
            UpdateCommand.OnCanExecuteChanged();
        }

        private void RemoveSketchFilePath()
        {
            if (SelectedSketchFilePath == null) return;
            SketchFilePaths.Remove(SelectedSketchFilePath);
            SelectedSketchFilePath = null;
        }

        public void SelectProduct(ProductDto product)
        {
            CodeLsf82 = product?.CodeLsf82 ?? 0;
            Detal = product?.Name;
            Name = string.IsNullOrWhiteSpace(Detal) ? null : $"Шаблон {Detal}";
        }

        public IReadOnlyList<RootItem> GetSelectedRootItems()
        {
            return RootItems.Where(item => item.IsChecked).Select(item => item.RootItem).ToList();
        }

        public MeasurementMapDictionary CreateNewDictionary()
        {
            return new MeasurementMapDictionary
            {
                Name = Name,
                Code_LSF82 = CodeLsf82,
                MeasurementsMapTypeFormId = SelectedFormId,
                Comment = Comment,
                SketchFilePaths = SketchFilePaths.ToList()
            };
        }

        public MeasurementMapDictionary CreateUpdatedDictionary()
        {
            return new MeasurementMapDictionary
            {
                Id = _dictionary.Id,
                Name = Name,
                Code_LSF82 = _dictionary.Code_LSF82,
                MeasurementsMapTypeFormId = SelectedFormId,
                MeasurementsMapTypeFormName = TypeForms.FirstOrDefault(form => form.Id == SelectedFormId)?.Name,
                Version = _dictionary.Version,
                IsActive = _dictionary.IsActive,
                Comment = Comment,
                SketchFilePaths = SketchFilePaths.ToList(),
                CreateDate = _dictionary.CreateDate,
                CreatedBy = _dictionary.CreatedBy,
                RecordDate = _dictionary.RecordDate,
                UpdatedBy = User?.Name
            };
        }

        public class RootItemSelectionViewModel : ObservableObject
        {
            public RootItem RootItem { get; }
            public string Name => RootItem.Izdel;

            private bool _isChecked;
            public bool IsChecked
            {
                get { return _isChecked; }
                set
                {
                    _isChecked = value;
                    NotifyPropertyChanged(nameof(IsChecked));
                }
            }

            public RootItemSelectionViewModel(RootItem rootItem, bool isChecked)
            {
                RootItem = rootItem;
                _isChecked = isChecked;
            }
        }
    }
}