using System;
using System.Collections.Generic;
using DefectListDomain.Models;
using DefectListWpfControl.DefectList.Factories;
using DefectListWpfControl.DefectList.Views;

namespace DefectListWpfControl.DefectList.Stores
{
    public class DefectListItemWindowManager
    {
        private readonly DefectListItemWindowFactory _windowFactory;
        private readonly Dictionary<int, DefectListItemWindow> _openedWindows;

        public event Action RequestOnLoadBomHeaders;

        public DefectListItemWindowManager(DefectListItemWindowFactory windowFactory)
        {
            _windowFactory = windowFactory;
            _openedWindows = new Dictionary<int, DefectListItemWindow>();
        }

        public void Open(BomHeader bomHeader)
        {
            if (bomHeader == null)
                throw new ArgumentNullException(nameof(bomHeader));

            DefectListItemWindow existingWindow;
            if (_openedWindows.TryGetValue(bomHeader.BomId, out existingWindow))
            {
                existingWindow.Focus();
                return;
            }

            var window = _windowFactory.Create(bomHeader);
            _openedWindows.Add(bomHeader.BomId, window);
            window.Closed += (sender, args) =>
            {
                DefectListItemWindow openedWindow;
                if (_openedWindows.TryGetValue(bomHeader.BomId, out openedWindow) &&
                    ReferenceEquals(openedWindow, window))
                {
                    _openedWindows.Remove(bomHeader.BomId);
                }

                RequestOnLoadBomHeaders?.Invoke();
            };

            try
            {
                window.Show();
            }
            catch
            {
                _openedWindows.Remove(bomHeader.BomId);
                throw;
            }
        }
    }
}
