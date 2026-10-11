using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using DefectListDomain.Models;
using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.DefectList.ViewModels;
using System.Linq;

namespace DefectListWpfControl.DefectList.Views
{
    public partial class MeasurementMapDictionaryListWindow : Window
    {
        public MeasurementMapDictionaryListWindow()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            var vm = DataContext as MeasurementMapDictionaryListViewModel;
            if (vm == null) return;

            BuildColumnFilters();
            vm.OpenItemsRequested += OnOpenItemsRequested;
            vm.OpenDictionaryEditRequested += OnOpenDictionaryEditRequested;
            vm.OpenDictionaryCreateRequested += OnOpenDictionaryCreateRequested;
            vm.OpenLookupRequested += OnOpenLookupRequested;
        }

        private void DataGridColumnFilter_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            var textBox = sender as TextBox;
            var viewModel = DataContext as MeasurementMapDictionaryListViewModel;
            var columnName = textBox?.Tag as string;
            if (textBox == null || string.IsNullOrWhiteSpace(columnName) || viewModel == null)
                return;

            viewModel.SetColumnFilter(columnName, textBox.Text);
        }

        private void BuildColumnFilters()
        {
            ColumnFilterGrid.Columns.Clear();
            ColumnFilterGrid.ItemsSource = new[] { new object() };

            foreach (var column in DataGridDictionaries.Columns)
            {
                if (string.IsNullOrWhiteSpace(column.SortMemberPath))
                    continue;

                var textBoxFactory = new FrameworkElementFactory(typeof(TextBox));
                textBoxFactory.SetValue(TextBox.TagProperty, column.SortMemberPath);
                textBoxFactory.SetValue(TextBox.HeightProperty, 27.0);
                textBoxFactory.SetValue(TextBox.PaddingProperty, new Thickness(5, 2, 5, 2));
                textBoxFactory.SetValue(TextBox.VerticalContentAlignmentProperty, VerticalAlignment.Center);
                textBoxFactory.SetValue(TextBox.ToolTipProperty, $"Фильтр столбца {column.Header}");
                textBoxFactory.AddHandler(TextBox.TextChangedEvent,
                    new TextChangedEventHandler(DataGridColumnFilter_OnTextChanged));

                var cellTemplate = new DataTemplate
                {
                    VisualTree = textBoxFactory
                };

                var filterColumn = new DataGridTemplateColumn
                {
                    Header = column.Header,
                    SortMemberPath = column.SortMemberPath,
                    CellTemplate = cellTemplate
                };
                BindingOperations.SetBinding(
                    filterColumn,
                    DataGridColumn.WidthProperty,
                    new Binding(nameof(DataGridColumn.Width)) { Source = column });
                ColumnFilterGrid.Columns.Add(filterColumn);
            }
        }

        private async void OnOpenDictionaryEditRequested(int dictionaryId)
        {
            var vm = DataContext as MeasurementMapDictionaryListViewModel;
            if (vm == null) return;

            var editVm = await vm.BuildDictionaryEditViewModel(dictionaryId);
            OpenDictionaryEditor(vm, editVm);
        }

        private void OnOpenDictionaryCreateRequested()
        {
            var vm = DataContext as MeasurementMapDictionaryListViewModel;
            OpenDictionaryEditor(vm, vm?.BuildDictionaryCreateViewModel());
        }

        private void OpenDictionaryEditor(
            MeasurementMapDictionaryListViewModel listVm,
            MeasurementMapDictionaryEditViewModel editVm)
        {
            if (listVm == null || editVm == null) return;

            var editWindow = new MeasurementMapDictionaryEditWindow
            {
                DataContext = editVm,
                Owner = this
            };
            editVm.OpenProductPickerRequested += () => OpenProductPicker(listVm, editVm, editWindow);
            editVm.SavedCallback = () => editWindow.Close();
            editWindow.ShowDialog();
        }

        private void OpenProductPicker(
            MeasurementMapDictionaryListViewModel listVm,
            MeasurementMapDictionaryEditViewModel editVm,
            Window owner)
        {
            var choiceProductVm = ChoiceProductViewModel.LoadViewModel(listVm.ProductsStore);
            var choiceProductWindow = new ChoiceProductWindow(choiceProductVm)
            {
                Owner = owner
            };

            choiceProductVm.ProductSelected += product =>
            {
                editVm.SelectProduct(product);
                choiceProductWindow.Close();
            };

            choiceProductWindow.ShowDialog();
        }

        // Открываем форму строк выбранного справочника
        private void OnOpenItemsRequested(int dictionaryId)
        {
            var vm = DataContext as MeasurementMapDictionaryListViewModel;
            if (vm == null) return;

            var itemsVm = vm.BuildItemsViewModel(dictionaryId);
            var itemsWindow = new MeasurementMapDictionaryItemsWindow
            {
                DataContext = itemsVm,
                Owner = this
            };

            // Пробрасываем запрос открытия формы редактирования строки
            itemsVm.OpenItemEditRequested += item => OnOpenItemEditRequested(item, itemsVm, itemsWindow);

            itemsWindow.ShowDialog();
        }

        // Открываем форму редактирования одной строки справочника
        private void OnOpenItemEditRequested(
            MeasurementMapDictionaryItem originalItem,
            MeasurementMapDictionaryItemsViewModel itemsVm,
            Window owner)
        {
            var editVm = itemsVm.BuildItemEditViewModel(originalItem);
            var editWindow = new MeasurementMapDictionaryItemEditWindow
            {
                DataContext = editVm,
                Owner = owner
            };

            editVm.OpenAlternativesRequested += () => OnOpenAlternativesRequested(editVm, editWindow);
            editVm.SavedCallback = () => editWindow.Close();

            editWindow.ShowDialog();
        }

        // Открываем окно выбора альтернатив метода ремонта
        private void OnOpenAlternativesRequested(
            MeasurementMapDictionaryItemEditViewModel editVm,
            Window owner)
        {
            var altVm = new RepairMethodAlternativesViewModel(
                editVm.RecommendedRepairMethods,
                editVm.SelectedAlternatives);

            var altWindow = new RepairMethodAlternativesWindow
            {
                DataContext = altVm,
                Owner = owner
            };

            altVm.AppliedCallback = () => altWindow.Close();

            altWindow.ShowDialog();
        }

        // Открываем универсальное окно нужного lookup-справочника
        private void OnOpenLookupRequested(LookupStore store)
        {
            var lookupVm = new LookupDictionaryViewModel(store);
            var lookupWindow = new LookupDictionaryWindow
            {
                DataContext = lookupVm,
                Owner = this
            };
            lookupWindow.ShowDialog();
            lookupVm.Dispose();
        }

        private void DataGrid_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var vm = DataContext as MeasurementMapDictionaryListViewModel;
            if (vm?.SelectedDictionary != null)
                vm.OpenItemsCommand.Execute(null);
        }

        protected override void OnClosed(EventArgs e)
        {
            var vm = DataContext as MeasurementMapDictionaryListViewModel;
            if (vm != null)
            {
                vm.OpenItemsRequested -= OnOpenItemsRequested;
                vm.OpenDictionaryEditRequested -= OnOpenDictionaryEditRequested;
                vm.OpenDictionaryCreateRequested -= OnOpenDictionaryCreateRequested;
                vm.OpenLookupRequested -= OnOpenLookupRequested;
                vm.Dispose();
            }
            base.OnClosed(e);
        }

        private void DataGridDictionaries_OnCopyingRowClipboardContent(object sender, DataGridRowClipboardEventArgs e)
        {
            var currentColumn = DataGridDictionaries.CurrentCell.Column;
            var itemViewModel = e.Item as MeasurementMapDictionaryViewModel;

            string resolvedText = null;

            if (itemViewModel != null)
            {
                if (ReferenceEquals(currentColumn, dataGridColumnId))
                    resolvedText = itemViewModel.Id.ToString();
                else if (ReferenceEquals(currentColumn, dataGridColumnCode_LSF82))
                    resolvedText = itemViewModel.Code_LSF82.ToString();
                else if (ReferenceEquals(currentColumn, dataGridColumnMeasurementsMapTypeFormName))
                    resolvedText = itemViewModel.MeasurementsMapTypeFormName;
                else if (ReferenceEquals(currentColumn, dataGridColumnVersion))
                    resolvedText = itemViewModel.Version.ToString();
                else if (ReferenceEquals(currentColumn, dataGridColumnIsActive))
                    resolvedText = itemViewModel.IsActive ? "Да" : "Нет";
                else if (ReferenceEquals(currentColumn, dataGridColumnComment))
                    resolvedText = itemViewModel.Comment;
                else if (ReferenceEquals(currentColumn, dataGridColumnCreatedBy))
                    resolvedText = itemViewModel.CreatedBy;
                else if (ReferenceEquals(currentColumn, dataGridColumnCreatedDate))
                    resolvedText = itemViewModel.CreateDate.ToString("yyyy-MM-dd HH:mm:ss");
                else
                {
                    // Обычные текстовые колонки
                    // Для них запись в e.ClipboardRowContent есть, ищем по ссылке на колонку,
                    // а не по индексу, т.к. индекс совпадает с DisplayIndex только
                    // если все колонки бы попадали в список, а это не так
                    var existing = e.ClipboardRowContent
                        .FirstOrDefault(c => ReferenceEquals(c.Column, currentColumn));
                    resolvedText = existing.Content as string;
                }
            }

            e.ClipboardRowContent.Clear();
            e.ClipboardRowContent.Add(new DataGridClipboardCellContent(
                e.Item,
                currentColumn,
                resolvedText));
        }
    }
}
