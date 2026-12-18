using System;
using DefectListDomain.Models;
using DefectListWpfControl.DefectList.ViewModels;
using DefectListWpfControl.DefectList.Views;

namespace DefectListWpfControl.DefectList.Factories
{
    public class DefectListItemWindowFactory
    {
        private readonly Func<DefectListItemViewModel> _viewModelFactory;

        public DefectListItemWindowFactory(Func<DefectListItemViewModel> viewModelFactory)
        {
            if (viewModelFactory == null)
                throw new ArgumentNullException(nameof(viewModelFactory));

            _viewModelFactory = viewModelFactory;
        }

        public DefectListItemWindow Create(BomHeader bomHeader)
        {
            if (bomHeader == null)
                throw new ArgumentNullException(nameof(bomHeader));

            var viewModel = _viewModelFactory();
            viewModel.BomHeader = bomHeader;

            return new DefectListItemWindow
            {
                DataContext = viewModel
            };
        }
    }
}
