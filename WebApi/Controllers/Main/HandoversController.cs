using Application.Features.Handovers.Commands;
using Application.Features.Handovers.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HandoverTrackingSystem.Models;
using Application.Features.Handovers.DTOs;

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
    public async Task<ActionResult> GetAll()
    {
        var handover = await _mediator.Send(new GetHandoverListQuery());
        return Ok(handover);
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var handover = await _mediator.Send(new GetHandoverByIdQuery() { Id = id });
        return Ok(handover);
    }

    [HttpGet("GetSentByUser/{userId}")]
    public async Task<ActionResult> GetSentByUser(int userId)
    {
        var all = await _mediator.Send(new GetHandoverListQuery());
        var filtered = all.Items
            .Where(h => h.SenderId == userId)
            .ToList();
        return Ok(filtered);
    }

    [HttpGet("GetReceivedByUser/{userId}")]
    public async Task<ActionResult> GetReceivedByUser(int userId)
    {
        var all = await _mediator.Send(new GetHandoverListQuery());
        var filtered = all.Items
            .Where(h => h.AcceptorId == userId)
            .ToList();
        return Ok(filtered);
    }

    [HttpGet("GetByReportId/{reportId}")]
    public async Task<ActionResult> GetByReportId(int reportId)
    {
        var all = await _mediator.Send(new GetHandoverListQuery());
        var filtered = all.Items.Where(h => h.ReportId == reportId).ToList();
        return Ok(filtered);
    }

    //[HttpPost("Create")]
    //public async Task<ActionResult<Handover>> Create([FromBody] Handover handover)
    //{
    //    var createdHandover = await _mediator.Send(new CreateHandoverCommand() { Handover = handover });
    //    return Ok(createdHandover);
    //}

    [HttpPost("Create")]
    public async Task<ActionResult> Create([FromBody] CreateHandoverResponseDto dto)
    {
        var handover = new Handover
        {
            ReportId = dto.ReportId,
            AcceptorId = dto.AcceptorId,
            AcceptorNote = dto.AcceptorNote,
            SenderId = dto.SenderId,
            SenderNote = dto.SenderNote,
            Status = dto.Status
        };
        var result = await _mediator.Send(new CreateHandoverCommand() { Handover = handover });
        return Ok(result);
    }

    //[HttpPut("Update")]
    //public async Task<ActionResult<Handover>> Updatet([FromBody] Handover handover)
    //{
    //    var updatedHandover = await _mediator.Send(new UpdateHandoverCommand() { Id = handover.Id });
    //    return Ok(updatedHandover);
    //}

    [HttpPut("Update")]
    public async Task<ActionResult> Update([FromBody] UpdateHandoverResponseDto dto)
    {
        var result = await _mediator.Send(new UpdateHandoverCommand()
        {
            Id = dto.Id,
            AcceptorNote = dto.AcceptorNote,
            Status = dto.Status
        });
        return Ok(result);
    }

    [HttpDelete("Delete/{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteHandoverCommand() { Id = id });
        return Ok(result);
    }
}
