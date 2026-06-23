using Application.Features.UserRoles.Queries;
using Application.Features.UserRoles.Commands;
using Application.Features.UserRoles.Queries;
using Domain.Entities;
using HandoverTrackingSystem.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Authorization;

[Route("api/[controller]")]
[ApiController]
public class UserRolesController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserRolesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetAll")]
    public async Task<ActionResult> GetAll()
    {
        var userRole = await _mediator.Send(new GetUserRoleListQuery());
        return Ok(userRole);
    }   

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var userRole = await _mediator.Send(new GetUserRoleByIdQuery() { Id = id });
        return Ok(userRole);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<UserRole>> Create([FromBody] UserRole userRole)
    {
        var createdUserRole = await _mediator.Send(new CreateUserRoleCommand() { UserRole = userRole });
        return Ok(createdUserRole);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<UserRole>> Updatet([FromBody] UserRole userRole)
    {
        var updatedUserRole = await _mediator.Send(new UpdateUserRoleCommand() { Id = userRole.Id });
        return Ok(updatedUserRole);
    }
    [HttpDelete("Delete")]
    public async Task<ActionResult<UserRole>> Delete([FromBody] UserRole userRole)
    {
        var deletedUserRole = await _mediator.Send(new DeleteUserRoleCommand() { Id = userRole.Id });
        return Ok(deletedUserRole);
    }


}
