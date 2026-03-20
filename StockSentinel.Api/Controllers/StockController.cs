using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockSentinel.Api.DTOs.Requests;
using StockSentinel.Api.Interfaces;
using StockSentinel.Api.Models;

namespace StockSentinel.Api.Controllers;

[ApiController]
[Route("api/stocks")]
public class StockController(
    IStockService stockService,
    IValidator<CreateStockRequest> validator
): ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Stock>>> GetAll()
        => Ok(await stockService.GetAllStocks());

    [HttpGet("{id}")]
    public async Task<ActionResult<Stock>> GetById(int id)
    {
        var stock = await stockService.GetByIdAsync(id);
        return stock is not null ? Ok(stock) : NotFound();
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<Stock>> Create(
        [FromBody] CreateStockRequest request
    )
    {
        var validationResult = await validator.ValidateAsync(request);

        if (!validationResult.IsValid) return BadRequest(validationResult.Errors);
        
        var stock = await stockService.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = stock.Id }, stock);
    }

    [HttpDelete]
    [Authorize]
    public async Task<ActionResult<Stock>> Delete(int id)
    {
        if (await stockService.Delete(id))
        {
            return Ok("Success");
        }

        return NotFound();
    }
}