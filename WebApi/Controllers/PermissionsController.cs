using Application.Features.Permissions.Commands;
using Application.Features.Permissions.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HandoverTrackingSystem.Models;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PermissionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PermissionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var report = await _mediator.Send(new GetPermissionByIdQuery() { Id = id });
        return Ok(report);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<Permission>> Create([FromBody] Permission report)
    {
        var createdPermission = await _mediator.Send(new CreatePermissionCommand() { Permission = report });
        return Ok(createdPermission);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<Permission>> Updatet([FromBody] Permission report)
    {
        var updatedPermission = await _mediator.Send(new UpdatePermissionCommand() { Id = report.Id });
        return Ok(updatedPermission);
    }
    [HttpDelete("Delete")]
    public async Task<ActionResult<Permission>> Delete([FromBody] Permission report)
    {
        var deletedPermission = await _mediator.Send(new DeletePermissionCommand() { Id = report.Id });
        return Ok(deletedPermission);
    }


}
