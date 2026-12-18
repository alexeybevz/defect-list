using System.IO;

namespace ReporterShared.Services.CreateReportService
{
    public interface IReportDirectory
    {
        string PathReportDirectory { get; }
        DirectoryInfo Create();
        void DeleteIfEmpty();
        void Open();
    }
}