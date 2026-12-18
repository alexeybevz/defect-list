using System;
using System.Threading.Tasks;

namespace ReporterShared.Services.CreateReportService
{
    public interface IReportExecutionLogger
    {
        Task<ReportExecutionResult<TResult>> CreateAsync<TResult>(
            string reportName,
            string reportDirectory,
            string createdBy,
            int? bomId,
            Func<string, Task<TResult>> createReport,
            Func<TResult, bool> isSuccess = null
        );
    }
}