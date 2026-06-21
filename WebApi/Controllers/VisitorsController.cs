using Application.Features.Visitors.Commands;
using Application.Features.Visitors.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HandoverTrackingSystem.Models;
using ShiftTrackingSystem.Models;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VisitorsController : ControllerBase
{
    private readonly IMediator _mediator;

    public VisitorsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var report = await _mediator.Send(new GetVisitorByIdQuery() { Id = id });
        return Ok(report);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<Visitor>> Create([FromBody] Visitor report)
    {
        var createdVisitor = await _mediator.Send(new CreateVisitorCommand() { Visitor = report });
        return Ok(createdVisitor);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<Visitor>> Updatet([FromBody] Visitor report)
    {
        var updatedVisitor = await _mediator.Send(new UpdateVisitorCommand() { Id = report.Id });
        return Ok(updatedVisitor);
    }
    [HttpDelete("Delete")]
    public async Task<ActionResult<Visitor>> Delete([FromBody] Visitor report)
    {
        var deletedVisitor = await _mediator.Send(new DeleteVisitorCommand() { Id = report.Id });
        return Ok(deletedVisitor);
    }
}
