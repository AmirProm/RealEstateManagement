using Microsoft.AspNetCore.Mvc;
using RealEstateManagement.Application.Owners.DTOs;
using RealEstateManagement.Application.Owners.Interfaces;

namespace RealEstateManagement.API.Controllers;

[ApiController]
[Route("api/owners")]
public sealed class OwnersController(
    IOwnerService ownerService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<OwnerDto>> Create(
        [FromBody] CreateOwnerRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var owner = await ownerService.CreateAsync(
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = owner.Id },
                owner);
        }
        catch (ArgumentException ex)
            when (ex.ParamName is "value" or "fullName")
        {
            var field = ex.ParamName == "value"
                ? "PhoneNumber"
                : "FullName";

            ModelState.AddModelError(field, ex.Message);

            return ValidationProblem(ModelState);
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OwnerDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var owner = await ownerService.GetByIdAsync(
            id,
            cancellationToken);

        if (owner is null)
        {
            return NotFound();
        }

        return Ok(owner);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OwnerDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var owners = await ownerService.GetAllAsync(
            cancellationToken);

        return Ok(owners);
    }
}