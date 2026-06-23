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
        //return Ok(new { Token = "your_generated_jwt_token" });
        UserLoginCommand loginCommand = new() { UserLoginDto = UserLoginDto };
        UserLoginDto result = await _mediator.Send(loginCommand);

        if(result.IsAuthorized == false) { return NotFound(); }

        return Ok(result);
    }
}
