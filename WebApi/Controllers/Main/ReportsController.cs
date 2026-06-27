using Application.Features.Reports.Queries;
using Application.Features.Reports.Commands;
using Application.Features.Reports.Queries;
using HandoverTrackingSystem.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Reports.DTOs;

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

    [HttpGet("GetAllVisitors")]
    public async Task<ActionResult> GetAllVisitors()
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


    [HttpGet("GetByCreatorId/{creatorId}")]
    public async Task<ActionResult> GetByCreatorId(int creatorId)
    {
        var all = await _mediator.Send(new GetReportListQuery());
        var filtered = all.Items
            .Where(r => r.CreatorId == creatorId)
            .ToList();
        return Ok(filtered);
    }

    [HttpPost("Create")]
    public async Task<ActionResult> Create([FromBody] CreateReportResponseDto dto)
    {
        var report = new Report
        {
            ReportDate = dto.ReportDate,
            CreatorId = dto.CreatorId,
            Note = dto.Note,
            Status = dto.Status,
            ShiftId = dto.ShiftId
        };
        var result = await _mediator.Send(new CreateReportCommand() { Report = report });
        return Ok(result);
    }


    [HttpPut("Update")]
    public async Task<ActionResult> Update([FromBody] UpdateReportCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("Delete/{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteReportCommand() { Id = id });
        return Ok(result);
    }


}
