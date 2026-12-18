namespace ReporterShared.Services.CreateReportService
{
    public interface IReportSender<T>
    {
        void Send(T report);
    }
}