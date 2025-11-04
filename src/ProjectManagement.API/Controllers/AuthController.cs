using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.DTOs;
using ProjectManagement.Application.Services;

namespace ProjectManagement.API.Controllers;

[ApiController]
[Route("api")]
public class AuthController : ControllerBase
{
    private readonly ITeamMemberService _teamMemberService;
    private readonly IValidator<LoginDto> _loginValidator;

    public AuthController(
        ITeamMemberService teamMemberService,
        IValidator<LoginDto> loginValidator)
    {
        _teamMemberService = teamMemberService;
        _loginValidator = loginValidator;
    }

    [HttpPost("login")]
    public async Task<ActionResult<TeamMemberDto>> Login([FromBody] LoginDto dto)
    {
        var validationResult = await _loginValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return BadRequest(new
            {
                message = "Errores de validación",
                errors = validationResult.Errors.Select(e => e.ErrorMessage)
            });
        }

        try
        {
            var member = await _teamMemberService.LoginAsync(dto);
            return Ok(member);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

