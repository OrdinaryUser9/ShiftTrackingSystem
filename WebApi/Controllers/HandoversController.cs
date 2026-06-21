using Application.Features.Handovers.Commands;
using Application.Features.Handovers.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HandoverTrackingSystem.Models;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HandoversController : ControllerBase
{
    private readonly IMediator _mediator;

    public HandoversController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var report = await _mediator.Send(new GetHandoverByIdQuery() { Id = id });
        return Ok(report);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<Handover>> Create([FromBody] Handover report)
    {
        var createdHandover = await _mediator.Send(new CreateHandoverCommand() { Handover = report });
        return Ok(createdHandover);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<Handover>> Updatet([FromBody] Handover report)
    {
        var updatedHandover = await _mediator.Send(new UpdateHandoverCommand() { Id = report.Id });
        return Ok(updatedHandover);
    }
    [HttpDelete("Delete")]
    public async Task<ActionResult<Handover>> Delete([FromBody] Handover report)
    {
        var deletedHandover = await _mediator.Send(new DeleteHandoverCommand() { Id = report.Id });
        return Ok(deletedHandover);
    }


}
