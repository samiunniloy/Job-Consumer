using Job.Contracts;
using MassTransit;
using MassTransit.Testing;
using Microsoft.AspNetCore.Mvc;

namespace Job.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobController:ControllerBase
    {

        private readonly IPublishEndpoint _publishEndpoint;
        public JobController(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        [HttpPost("generate-report")]
        public async Task<IActionResult> GenerateReport([FromBody] SubmitReportRequest request)
        {
            var job = new GenerateReportJob
            {
                ReportId = Guid.NewGuid(),
                RequestedBy = request.RequestedBy
            };
            await _publishEndpoint.Publish(job);
            return Accepted(new { Message = "Report generation job submitted.", Job = job });
        }
    }
    public record SubmitReportRequest
    {
        public string RequestedBy { get; init; } = default!;
    }
}
