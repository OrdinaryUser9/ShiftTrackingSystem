using Application.Features.UserRoles.Commands;
using Application.Features.UserRoles.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HandoverTrackingSystem.Models;
using Domain.Entities;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserRolesController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserRolesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var report = await _mediator.Send(new GetUserRoleByIdQuery() { Id = id });
        return Ok(report);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<UserRole>> Create([FromBody] UserRole report)
    {
        var createdUserRole = await _mediator.Send(new CreateUserRoleCommand() { UserRole = report });
        return Ok(createdUserRole);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<UserRole>> Updatet([FromBody] UserRole report)
    {
        var updatedUserRole = await _mediator.Send(new UpdateUserRoleCommand() { Id = report.Id });
        return Ok(updatedUserRole);
    }
    [HttpDelete("Delete")]
    public async Task<ActionResult<UserRole>> Delete([FromBody] UserRole report)
    {
        var deletedUserRole = await _mediator.Send(new DeleteUserRoleCommand() { Id = report.Id });
        return Ok(deletedUserRole);
    }


}
