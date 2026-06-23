using Application.Features.Reports.Queries;
using Application.Features.Reports.Commands;
using Application.Features.Reports.Queries;
using HandoverTrackingSystem.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Main;

[Route("api/[controller]")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReportsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetAll")]
    public async Task<ActionResult> GetAll()
    {
        var report = await _mediator.Send(new GetReportListQuery());
        return Ok(report);
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var report = await _mediator.Send(new GetReportByIdQuery() { Id = id });
        return Ok(report);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<Report>> Create([FromBody] Report report)
    {
        var createdReport = await _mediator.Send(new CreateReportCommand() { Report = report });
        return Ok(createdReport);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<Report>> Updatet([FromBody] Report report)
    {
        var updatedReport = await _mediator.Send(new UpdateReportCommand() { Id = report.Id });
        return Ok(updatedReport);
    }
    [HttpDelete("Delete")]
    public async Task<ActionResult<Report>> Delete([FromBody] Report report)
    {
        var deletedReport = await _mediator.Send(new DeleteReportCommand() { Id = report.Id });
        return Ok(deletedReport);
    }


}
