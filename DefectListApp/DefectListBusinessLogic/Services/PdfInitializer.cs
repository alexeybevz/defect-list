using QuestPDF.Drawing;
using System;
using System.IO;

namespace DefectListBusinessLogic.Services
{
    public static class PdfInitializer
    {
        private static bool _initialized;
        private static readonly object LockObject = new object();

        public static void Initialize()
        {
            if (_initialized)
                return;

            lock (LockObject)
            {
                if (_initialized)
                    return;

                var fontsPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Fonts");

                FontManager.RegisterFontsFromDirectory(fontsPath);

                _initialized = true;
            }
        }
    }
}
