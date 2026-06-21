using Application.Features.RolePermissions.Commands;
using Application.Features.RolePermissions.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HandoverTrackingSystem.Models;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RolePermissionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RolePermissionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var report = await _mediator.Send(new GetRolePermissionByIdQuery() { Id = id });
        return Ok(report);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<RolePermission>> Create([FromBody] RolePermission report)
    {
        var createdRolePermission = await _mediator.Send(new CreateRolePermissionCommand() { RolePermission = report });
        return Ok(createdRolePermission);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<RolePermission>> Updatet([FromBody] RolePermission report)
    {
        var updatedRolePermission = await _mediator.Send(new UpdateRolePermissionCommand() { Id = report.Id });
        return Ok(updatedRolePermission);
    }
    [HttpDelete("Delete")]
    public async Task<ActionResult<RolePermission>> Delete([FromBody] RolePermission report)
    {
        var deletedRolePermission = await _mediator.Send(new DeleteRolePermissionCommand() { Id = report.Id });
        return Ok(deletedRolePermission);
    }


}
