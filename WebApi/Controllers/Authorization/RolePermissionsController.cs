using Application.Features.Permissions.Queries;
using Application.Features.RolePermissions.Commands;
using Application.Features.RolePermissions.Queries;
using HandoverTrackingSystem.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Authorization;

[Route("api/[controller]")]
[ApiController]
public class RolePermissionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RolePermissionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetAll")]
    public async Task<ActionResult> GetAll()
    {
        var rolePermission = await _mediator.Send(new GetRolePermissionListQuery());
        return Ok(rolePermission);
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var rolePermission = await _mediator.Send(new GetRolePermissionByIdQuery() { Id = id });
        return Ok(rolePermission);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<RolePermission>> Create([FromBody] RolePermission rolePermission)
    {
        var createdRolePermission = await _mediator.Send(new CreateRolePermissionCommand() { RolePermission = rolePermission });
        return Ok(createdRolePermission);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<RolePermission>> Updatet([FromBody] RolePermission rolePermission)
    {
        var updatedRolePermission = await _mediator.Send(new UpdateRolePermissionCommand() { Id = rolePermission.Id });
        return Ok(updatedRolePermission);
    }
    [HttpDelete("Delete")]
    public async Task<ActionResult<RolePermission>> Delete([FromBody] RolePermission rolePermission)
    {
        var deletedRolePermission = await _mediator.Send(new DeleteRolePermissionCommand() { Id = rolePermission.Id });
        return Ok(deletedRolePermission);
    }


}
