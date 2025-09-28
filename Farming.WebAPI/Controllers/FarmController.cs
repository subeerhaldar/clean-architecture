using Microsoft.AspNetCore.Mvc;
using Farming.Application.UseCases.Queries;
using Farming.Application.Interfaces;
using MediatR;

namespace Farming.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FarmController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICropService _cropService;

    public FarmController(IMediator mediator, ICropService cropService)
    {
        _mediator = mediator;
        _cropService = cropService;
    }

    [HttpGet("{id}/status")]
    public async Task<IActionResult> GetFarmStatus(int id)
    {
        var result = await _cropService.GetFarmStatusAsync(id);
        return Ok(result);
    }
}