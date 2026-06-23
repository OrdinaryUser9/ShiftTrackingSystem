using Application.Features.Users.Queries;
using Application.Features.Users.Commands;
using Application.Features.Users.Queries;
using HandoverTrackingSystem.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Authorization;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetAll")]
    public async Task<ActionResult> GetAll()
    {
        var user = await _mediator.Send(new GetUserListQuery());
        return Ok(user);
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var user = await _mediator.Send(new GetUserByIdQuery() { Id = id });
        return Ok(user);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<User>> Create([FromBody] User user)
    {
        var createdUser = await _mediator.Send(new CreateUserCommand() { User = user });
        return Ok(createdUser);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<User>> Updatet([FromBody] User user)
    {
        var updatedUser = await _mediator.Send(new UpdateUserCommand() { Id = user.Id });
        return Ok(updatedUser);
    }
    [HttpDelete("Delete")]
    public async Task<ActionResult<User>> Delete([FromBody] User user)
    {
        var deletedUser = await _mediator.Send(new DeleteUserCommand() { Id = user.Id });
        return Ok(deletedUser);
    }
}
