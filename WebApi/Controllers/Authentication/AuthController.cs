using Application.Features.Authentication.Commands;
using Application.Features.Authentication.DTOs;
using Application.Features.Roles.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Authentication;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("Login")]
    public async Task<ActionResult> Login([FromBody] UserLoginDto UserLoginDto)
    {
        UserLoginCommand loginCommand = new() { UserLoginDto = UserLoginDto };
        UserLoginResponseDto result = await _mediator.Send(loginCommand);

        if (result.IsAuthorized == false) { return NotFound(); }

        return Ok(result);
    }
}
