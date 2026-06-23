using Application.Features.Roles.Queries;
using Application.Features.Roles.Commands;
using Application.Features.Roles.Queries;
using HandoverTrackingSystem.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Authorization;

[Route("api/[controller]")]
[ApiController]
public class RolesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RolesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetAll")]
    public async Task<ActionResult> GetAll()
    {
        var role = await _mediator.Send(new GetRoleListQuery());
        return Ok(role);
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var role = await _mediator.Send(new GetRoleByIdQuery() { Id = id });
        return Ok(role);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<Role>> Create([FromBody] Role role)
    {
        var createdRole = await _mediator.Send(new CreateRoleCommand() { Role = role });
        return Ok(createdRole);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<Role>> Updatet([FromBody] Role role)
    {
        var updatedRole = await _mediator.Send(new UpdateRoleCommand() { Id = role.Id });
        return Ok(updatedRole);
    }
    [HttpDelete("Delete")]
    public async Task<ActionResult<Role>> Delete([FromBody] Role role)
    {
        var deletedRole = await _mediator.Send(new DeleteRoleCommand() { Id = role.Id });
        return Ok(deletedRole);
    }


}
