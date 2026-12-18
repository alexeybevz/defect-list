using System;
using System.Collections.Generic;

namespace ReporterShared.Services.CreateReportService
{
    public interface IReportBuilder<T>
    {
        List<T> Create();
    }

    public interface IReportBatchBuilder<T>
    {
        event EventHandler<ReportBatchCreatedEventArgs<T>> ReportBatchCreated;
        void Create(int batchSize);
    }

    public class ReportBatchCreatedEventArgs<T> : EventArgs
    {
        public IList<T> Reports { get; }

        public ReportBatchCreatedEventArgs(IList<T> reports)
        {
            Reports = reports;
        }
    }
}