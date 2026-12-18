using DefectListWpfControl.DefectList.Stores;
using DefectListWpfControl.DefectList.ViewModels;
using DefectListWpfControl.ViewModelImplement;

namespace DefectListWpfControl.DefectList.Commands.BomHeaderCommands
{
    public class ExecuteDoubleClickOnBomHeaderCommand : CommandBase
    {
        private readonly DefectListItemWindowManager _windowManager;

        public ExecuteDoubleClickOnBomHeaderCommand(DefectListItemWindowManager windowManager)
        {
            _windowManager = windowManager;
        }

        public override void Execute(object parameter = null)
        {
            var bomHeaderViewModel = parameter as BomHeaderViewModel;
            if (bomHeaderViewModel != null)
            {
                var cmd = new DoubleClickBomHeaderCommand(_windowManager, bomHeaderViewModel);
                cmd.Execute(null);
            }
        }
    }
}