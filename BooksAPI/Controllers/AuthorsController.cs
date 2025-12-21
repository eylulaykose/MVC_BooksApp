using BooksAPP.Features.Authors;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BooksAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
//[Authorize(Roles = "Admin")]
public class AuthorsController : ControllerBase
{
    private readonly IMediator _mediator;
    
    public AuthorsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var query = await _mediator.Send(new AuthorQueryRequest());
        
        var list = await query.ToListAsync();
        
        return Ok(list);

    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var query = await _mediator.Send(new AuthorQueryRequest());

        
        var item = await query.SingleOrDefaultAsync(groupResponse => groupResponse.Id == id);
        
        if (item is null)
            return NotFound();
        
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Post(AuthorCreateRequest request)
    {
        if (ModelState.IsValid)
        {
            var response = await _mediator.Send(request);

            if (response.IsSuccessful)
            {
                return CreatedAtAction(nameof(Get), new { id = response.Id }, response);
            }
            
            return BadRequest(response);
        }
        return BadRequest(ModelState);
    }

    [HttpPut]
    public async Task<IActionResult> Put(AuthorUpdateRequest request)
    {
        if (ModelState.IsValid)
        {
            var response = await _mediator.Send(request);
            
            if (response.IsSuccessful)
            {
                return NoContent();
            }
            
            return BadRequest(response);
        }
        
        return BadRequest(ModelState);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _mediator.Send(new AuthorDeleteRequest() { Id = id });

        if (response.IsSuccessful)
        {
            return NoContent(); 
        }
        return BadRequest(response);
    }
}