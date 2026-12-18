using System.Collections.Generic;

namespace ReporterShared.Services.CreateReportService
{
    public interface IParmBuilder<P>
    {
        List<P> Create();
    }
}