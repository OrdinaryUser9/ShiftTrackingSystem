using Application.Features.Shifts.Commands;
using Application.Features.Shifts.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HandoverTrackingSystem.Models;
using ShiftTrackingSystem.Models;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShiftsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ShiftsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var report = await _mediator.Send(new GetShiftByIdQuery() { Id = id });
        return Ok(report);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<Shift>> Create([FromBody] Shift report)
    {
        var createdShift = await _mediator.Send(new CreateShiftCommand() { Shift = report });
        return Ok(createdShift);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<Shift>> Updatet([FromBody] Shift report)
    {
        var updatedShift = await _mediator.Send(new UpdateShiftCommand() { Id = report.Id });
        return Ok(updatedShift);
    }
    [HttpDelete("Delete")]
    public async Task<ActionResult<Shift>> Delete([FromBody] Shift report)
    {
        var deletedShift = await _mediator.Send(new DeleteShiftCommand() { Id = report.Id });
        return Ok(deletedShift);
    }


}
