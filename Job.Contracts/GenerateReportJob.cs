
namespace Job.Contracts
{
    public record GenerateReportJob
    {
        public Guid ReportId { get; init; }
        public string RequestedBy { get; init; }
    }
    public record JobProgress(Guid JobId, string Message);
}