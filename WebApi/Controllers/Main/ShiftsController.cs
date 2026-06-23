using Application.Features.Shifts.Queries;
using Application.Features.Shifts.Commands;
using Application.Features.Shifts.Queries;
using HandoverTrackingSystem.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShiftTrackingSystem.Models;

namespace WebApi.Controllers.Main;

[Route("api/[controller]")]
[ApiController]
public class ShiftsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ShiftsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetAll")]
    public async Task<ActionResult> GetAll()
    {
        var shift = await _mediator.Send(new GetShiftListQuery());
        return Ok(shift);
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var shift = await _mediator.Send(new GetShiftByIdQuery() { Id = id });
        return Ok(shift);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<Shift>> Create([FromBody] Shift shift)
    {
        var createdShift = await _mediator.Send(new CreateShiftCommand() { Shift = shift });
        return Ok(createdShift);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<Shift>> Updatet([FromBody] Shift shift)
    {
        var updatedShift = await _mediator.Send(new UpdateShiftCommand() { Id = shift.Id });
        return Ok(updatedShift);
    }

    [HttpDelete("Delete")]
    public async Task<ActionResult<Shift>> Delete([FromBody] Shift shift)
    {
        var deletedShift = await _mediator.Send(new DeleteShiftCommand() { Id = shift.Id });
        return Ok(deletedShift);
    }


}
