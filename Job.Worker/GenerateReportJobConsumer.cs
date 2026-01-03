using Job.Contracts;
using MassTransit;

namespace Job.Worker
{
    public class GenerateReportJobConsumer : IJobConsumer<GenerateReportJob>
    {
        public async Task Run(JobContext<GenerateReportJob> context)
        {
            var reportId = context.Job.ReportId;
            var requestedBy = context.Job.RequestedBy;
            Console.WriteLine($"Starting report generation. ReportId: {reportId}, RequestedBy: {requestedBy}");
            for(int i=0;i<5;i++)
            {
                Console.WriteLine($"Generating report {reportId}: {((i + 1) * 20)}% complete...");
                await Task.Delay(1000); // Simulate work
                await context.Publish(new JobProgress(context.JobId, $"Step {i}/5 completed"));
            }
            Console.WriteLine($"Report generation completed. ReportId: {reportId}");
        }
    }
}
