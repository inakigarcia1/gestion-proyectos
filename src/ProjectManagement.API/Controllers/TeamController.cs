using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.DTOs;
using ProjectManagement.Application.Services;

namespace ProjectManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamController : ControllerBase
{
    private readonly ITeamMemberService _teamMemberService;
    private readonly IValidator<CreateTeamMemberDto> _createTeamMemberValidator;
    private readonly IValidator<UpdateTeamMemberDto> _updateTeamMemberValidator;

    public TeamController(
        ITeamMemberService teamMemberService,
        IValidator<CreateTeamMemberDto> createTeamMemberValidator,
        IValidator<UpdateTeamMemberDto> updateTeamMemberValidator)
    {
        _teamMemberService = teamMemberService;
        _createTeamMemberValidator = createTeamMemberValidator;
        _updateTeamMemberValidator = updateTeamMemberValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TeamMemberDto>>> GetTeam()
    {
        var members = await _teamMemberService.GetAllTeamMembersAsync();
        return Ok(members);
    }

    [HttpPost]
    public async Task<ActionResult<TeamMemberDto>> CreateTeamMember([FromBody] CreateTeamMemberDto dto)
    {
        var validationResult = await _createTeamMemberValidator.ValidateAsync(dto);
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
            var member = await _teamMemberService.CreateTeamMemberAsync(dto);
            return CreatedAtAction(nameof(GetTeam), new { id = member.Id }, member);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UpdateTeamMemberDto>> UpdateTeamMember(Guid id, [FromBody] UpdateTeamMemberDto dto)
    {
        if (id != dto.Id)
            return BadRequest(new { message = "El ID de la URL no coincide con el ID del cuerpo." });

        var validationResult = await _updateTeamMemberValidator.ValidateAsync(dto);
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
            var member = await _teamMemberService.UpdateTeamMemberAsync(id, dto);
            return Ok(member);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTeamMember(Guid id)
    {
        try
        {
            await _teamMemberService.DeleteTeamMemberAsync(id);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

