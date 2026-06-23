using Application.Features.Handovers.Queries;
using Application.Features.Permissions.Commands;
using Application.Features.Permissions.Queries;
using HandoverTrackingSystem.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Authorization;

[Route("api/[controller]")]
[ApiController]
public class PermissionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PermissionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetAll")]
    public async Task<ActionResult> GetAll()
    {
        var permission = await _mediator.Send(new GetPermissionListQuery());
        return Ok(permission);
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var permission = await _mediator.Send(new GetPermissionByIdQuery() { Id = id });
        return Ok(permission);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<Permission>> Create([FromBody] Permission permission)
    {
        var createdPermission = await _mediator.Send(new CreatePermissionCommand() { Permission = permission });
        return Ok(createdPermission);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<Permission>> Updatet([FromBody] Permission permission)
    {
        var updatedPermission = await _mediator.Send(new UpdatePermissionCommand() { Id = permission.Id });
        return Ok(updatedPermission);
    }
    [HttpDelete("Delete")]
    public async Task<ActionResult<Permission>> Delete([FromBody] Permission permission)
    {
        var deletedPermission = await _mediator.Send(new DeletePermissionCommand() { Id = permission.Id });
        return Ok(deletedPermission);
    }


}
