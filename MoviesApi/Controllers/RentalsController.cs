using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using MoviesApi.DTOs;
using MoviesApi.Services;

namespace MoviesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RentalsController(IRentalService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, int.MaxValue)] int pageSize = 10)
    {
        var result = await service.ListAsync(page, pageSize);
        Response.Headers["X-Total-Count"] = result.TotalCount.ToString();
        return Ok(result.Items);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        await service.GetAsync(id) is { } item ? Ok(item) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Create(CreateRentalDTO dto)
    {
        var result = await service.CreateAsync(dto);
        return result.Value is { } item
            ? CreatedAtAction(nameof(GetById), new { id = item.Id }, item)
            : ToHttp(result.Result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateRentalDTO dto) =>
        ToHttp(await service.UpdateAsync(id, dto));

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(int id, PatchRentalDTO dto) =>
        ToHttp(await service.PatchAsync(id, dto));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) => ToHttp(await service.DeleteAsync(id));

    [HttpPost("{id:int}/return")]
    public async Task<IActionResult> Return(int id) => ToHttp(await service.ReturnAsync(id));

    private IActionResult ToHttp(Result result) => result.Outcome switch
    {
        Outcome.Success => NoContent(),
        Outcome.Missing => Problem(statusCode: 404, detail: result.Message),
        Outcome.Conflict => Problem(statusCode: 409, detail: result.Message),
        _ => Problem(statusCode: 400, detail: result.Message)
    };
}
