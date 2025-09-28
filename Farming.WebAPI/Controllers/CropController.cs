using Microsoft.AspNetCore.Mvc;
using Farming.Application.UseCases.Commands;
using Farming.Application.Interfaces;
using MediatR;

namespace Farming.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CropController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICropService _cropService;

    public CropController(IMediator mediator, ICropService cropService)
    {
        _mediator = mediator;
        _cropService = cropService;
    }

    [HttpPost]
    public async Task<IActionResult> PlantCrop([FromBody] PlantCropCommand command)
    {
        var result = await _cropService.PlantCropAsync(command);
        return Ok(result);
    }
}