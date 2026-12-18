using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace DefectListWpfControl.DefectList.Views
{
    /// <summary>
    /// Interaction logic for ConsolidateBomItemsWindow.xaml
    /// </summary>
    public partial class ConsolidateBomItemsWindow : Window
    {
        public ConsolidateBomItemsWindow()
        {
            InitializeComponent();
        }
        
        private void DataGrid_CopyingRowClipboardContent(object sender, DataGridRowClipboardEventArgs e)
        {
            var visibleColumns = ConsolidatedBomItemsDataGrid.Columns.Where(x => x.Visibility == Visibility.Visible).ToList();
            var index = visibleColumns.IndexOf(ConsolidatedBomItemsDataGrid.CurrentCell.Column);

            var currentCell = e.ClipboardRowContent[index];
            e.ClipboardRowContent.Clear();
            e.ClipboardRowContent.Add(currentCell);
        }
    }
}
