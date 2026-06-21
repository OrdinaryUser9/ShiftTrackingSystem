using Application.Features.Users.Commands;
using Application.Features.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HandoverTrackingSystem.Models;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("GetById/{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var report = await _mediator.Send(new GetUserByIdQuery() { Id = id });
        return Ok(report);
    }

    [HttpPost("Create")]
    public async Task<ActionResult<User>> Create([FromBody] User report)
    {
        var createdUser = await _mediator.Send(new CreateUserCommand() { User = report });
        return Ok(createdUser);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<User>> Updatet([FromBody] User report)
    {
        var updatedUser = await _mediator.Send(new UpdateUserCommand() { Id = report.Id });
        return Ok(updatedUser);
    }
    [HttpDelete("Delete")]
    public async Task<ActionResult<User>> Delete([FromBody] User report)
    {
        var deletedUser = await _mediator.Send(new DeleteUserCommand() { Id = report.Id });
        return Ok(deletedUser);
    }
}
