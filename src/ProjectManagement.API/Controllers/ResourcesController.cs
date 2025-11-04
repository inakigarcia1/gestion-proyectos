using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.DTOs;
using ProjectManagement.Application.Services;

namespace ProjectManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResourcesController : ControllerBase
{
    private readonly IResourceService _resourceService;
    private readonly IValidator<CreateResourceDto> _createResourceValidator;
    private readonly IValidator<ResourceDto> _updateResourceValidator;

    public ResourcesController(
        IResourceService resourceService,
        IValidator<CreateResourceDto> createResourceValidator,
        IValidator<ResourceDto> updateResourceValidator)
    {
        _resourceService = resourceService;
        _createResourceValidator = createResourceValidator;
        _updateResourceValidator = updateResourceValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ResourceDto>>> GetResources()
    {
        var resources = await _resourceService.GetAllResourcesAsync();
        return Ok(resources);
    }

    [HttpPost]
    public async Task<ActionResult<ResourceDto>> CreateResource([FromBody] CreateResourceDto dto)
    {
        var validationResult = await _createResourceValidator.ValidateAsync(dto);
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
            var resource = await _resourceService.CreateResourceAsync(dto);
            return CreatedAtAction(nameof(GetResources), new { id = resource.Id }, resource);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ResourceDto>> UpdateResource(Guid id, [FromBody] ResourceDto dto)
    {
        if (id != dto.Id)
            return BadRequest(new { message = "El ID de la URL no coincide con el ID del cuerpo." });

        var validationResult = await _updateResourceValidator.ValidateAsync(dto);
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
            var resource = await _resourceService.UpdateResourceAsync(id, dto);
            return Ok(resource);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteResource(Guid id)
    {
        try
        {
            await _resourceService.DeleteResourceAsync(id);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

