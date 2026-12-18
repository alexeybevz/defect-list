using System.Collections.Generic;
using System.IO;

namespace DefectListBusinessLogic.Services
{
    public static class MeasurementMapDictionarySketchFileValidator
    {
        public static void EnsureFilesExist(IEnumerable<string> filePaths)
        {
            if (filePaths == null)
                return;

            foreach (var filePath in filePaths)
            {
                if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                    throw new FileNotFoundException(
                        $"Файл эскиза не найден или недоступен: {filePath}",
                        filePath);
            }
        }
    }
}