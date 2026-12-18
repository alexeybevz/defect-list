using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace ReporterShared.Services.CreateReportService
{
    public class ReportDirectory : IReportDirectory
    {
        DirectoryInfo reportDirectory;

        public string PathReportDirectory { get; }

        /// <summary>
        /// Created a default report directory (\AppBaseDirectory\Reports\userName)
        /// </summary>
        /// <param name="userName"></param>
        public ReportDirectory(string userName)
        {
            if (string.IsNullOrEmpty(userName))
                throw new ArgumentException("Не указан пользователь при создании директории для сохранения отчетов.");

            PathReportDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", userName);
        }

        /// <summary>
        /// Created a report directory on specified path
        /// </summary>
        /// <param name="path"></param>
        public ReportDirectory(DirectoryInfo path)
        {
            if (path == null)
                throw new ArgumentException("Не указан путь при создании директории для сохранения отчетов.");

            PathReportDirectory = path.FullName;
        }

        public DirectoryInfo Create()
        {
            reportDirectory = Directory.CreateDirectory(PathReportDirectory);
            return reportDirectory;
        }

        /// <summary>
        /// Deleted an empty report directory
        /// </summary>
        public void DeleteIfEmpty()
        {
            if (reportDirectory != null && IsEmptyDirectory())
                Directory.Delete(reportDirectory.FullName);
        }

        public void Open()
        {
            if (reportDirectory != null && !IsEmptyDirectory())
                Process.Start("explorer.exe", reportDirectory.FullName);
        }

        private bool IsEmptyDirectory()
        {
            return !Directory.GetFiles(PathReportDirectory).Any() &&
                   !Directory.GetDirectories(PathReportDirectory).Any();
        }
    }
}