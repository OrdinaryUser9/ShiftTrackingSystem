using Application.Features.Visitors.Queries;
using Application.Features.Visitors.Commands;
using Application.Features.Visitors.Queries;
using HandoverTrackingSystem.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShiftTrackingSystem.Models;
using Application.Features.Visitors.DTOs;

namespace WebApi.Controllers.Main;

[Route("api/[controller]")]
[ApiController]
public class VisitorsController : ControllerBase
{
    private readonly IMediator _mediator;

    public VisitorsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetAll")]
    public async Task<ActionResult> GetAll()
    {
        var visitor = await _mediator.Send(new GetVisitorListQuery());
        return Ok(visitor);
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var visitor = await _mediator.Send(new GetVisitorByIdQuery() { Id = id });
        return Ok(visitor);
    }

    [HttpPost("Create")]
    public async Task<ActionResult> Create([FromBody] CreateVisitorResponseDto dto)
    {
        var visitor = new Visitor
        {
            FullName = dto.FullName,
            DocumentName = dto.DocumentName,
            VisitorType = dto.VisitorType,
            EntryTime = dto.EntryTime,
            LeaveTime = dto.LeaveTime,
            ReportId = dto.ReportId
        };
        var result = await _mediator.Send(new CreateVisitorCommand() { Visitor = visitor });
        return Ok(result);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<Visitor>> Updatet([FromBody] Visitor visitor)
    {
        var updatedVisitor = await _mediator.Send(new UpdateVisitorCommand() { Id = visitor.Id });
        return Ok(updatedVisitor);
    }

    [HttpDelete("Delete/{id}")]
    public async Task<ActionResult<Visitor>> Delete(int id)
    {
        var deletedVisitor = await _mediator.Send(new DeleteVisitorCommand() { Id = id });
        return Ok(deletedVisitor);
    }
}
