using Application.Features.Handovers.Commands;
using Application.Features.Handovers.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HandoverTrackingSystem.Models;

namespace WebApi.Controllers.Main;

[Route("api/[controller]")]
[ApiController]
public class HandoversController : ControllerBase
{
    private readonly IMediator _mediator;

    public HandoversController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetAll")]
    public async Task<ActionResult> GetById(int id)
    {
        var handover = await _mediator.Send(new GetHandoverByIdQuery() { Id = id });
        return Ok(handover);
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetAll()
    {
        var handover = await _mediator.Send(new GetHandoverListQuery());
        return Ok(handover);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<Handover>> Create([FromBody] Handover handover)
    {
        var createdHandover = await _mediator.Send(new CreateHandoverCommand() { Handover = handover });
        return Ok(createdHandover);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<Handover>> Updatet([FromBody] Handover handover)
    {
        var updatedHandover = await _mediator.Send(new UpdateHandoverCommand() { Id = handover.Id });
        return Ok(updatedHandover);
    }
    [HttpDelete("Delete")]
    public async Task<ActionResult<Handover>> Delete([FromBody] Handover handover)
    {
        var deletedHandover = await _mediator.Send(new DeleteHandoverCommand() { Id = handover.Id });
        return Ok(deletedHandover);
    }


}
