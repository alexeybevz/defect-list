using System.Windows;

namespace DefectListWpfControl.DefectList.Views
{
    /// <summary>
    /// Interaction logic for RepairMethodToItemEditWindow.xaml
    /// </summary>
    public partial class RepairMethodToItemEditWindow : Window
    {
        public RepairMethodToItemEditWindow()
        {
            InitializeComponent();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
