using Application.Features.Roles.Commands;
using Application.Features.Roles.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HandoverTrackingSystem.Models;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RolesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RolesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var report = await _mediator.Send(new GetRoleByIdQuery() { Id = id });
        return Ok(report);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<Role>> Create([FromBody] Role report)
    {
        var createdRole = await _mediator.Send(new CreateRoleCommand() { Role = report });
        return Ok(createdRole);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<Role>> Updatet([FromBody] Role report)
    {
        var updatedRole = await _mediator.Send(new UpdateRoleCommand() { Id = report.Id });
        return Ok(updatedRole);
    }
    [HttpDelete("Delete")]
    public async Task<ActionResult<Role>> Delete([FromBody] Role report)
    {
        var deletedRole = await _mediator.Send(new DeleteRoleCommand() { Id = report.Id });
        return Ok(deletedRole);
    }


}
