using System.Collections.Generic;

namespace ReporterShared.Services.CreateReportService
{
    /// <summary>
    /// Allow create and send reports
    /// </summary>
    /// <typeparam name="R">Class of Report</typeparam>
    public class Reporter<R>
    {
        private readonly IReportBuilder<R> reportBuilder;
        private readonly IReportBatchBuilder<R> reportBatchBuilder;
        private readonly IReportSender<R> reportSender;
        private int reportsCount;
        private readonly int batchSize;

        public Reporter(IReportBuilder<R> reportBuilder, IReportSender<R> reportSender)
        {
            this.reportBuilder = reportBuilder;
            this.reportSender = reportSender;
        }

        public Reporter(IReportBatchBuilder<R> reportBatchBuilder, IReportSender<R> reportSender, int batchSize = 10)
        {
            this.reportBatchBuilder = reportBatchBuilder;
            this.reportSender = reportSender;
            this.batchSize = batchSize;
        }

        public int SendReports()
        {
            reportsCount = 0;

            if (reportBuilder != null)
                Send(reportBuilder.Create());
            
            if (reportBatchBuilder != null)
            {
                reportBatchBuilder.ReportBatchCreated += ReportBatchBuilder_ReportBatchCreated;
                reportBatchBuilder.Create(batchSize);
                reportBatchBuilder.ReportBatchCreated -= ReportBatchBuilder_ReportBatchCreated;
            }

            return reportsCount;
        }

        private void ReportBatchBuilder_ReportBatchCreated(object sender, ReportBatchCreatedEventArgs<R> e)
        {
            Send(e.Reports);
        }

        private void Send(IEnumerable<R> reports)
        {
            foreach (var rpt in reports)
            {
                reportSender.Send(rpt);
                reportsCount++;
            }
        }
    }
}