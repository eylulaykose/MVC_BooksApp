using BooksAPP.Features.Books;
using CORE.APP.Model;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BooksAPI.Controllers;


[Route("api/[controller]")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly ILogger<BooksController> _logger;
    private readonly IMediator _mediator;
    
    public BooksController(ILogger<BooksController> logger, IMediator mediator)
    {
        _logger = logger;
        _mediator = mediator;
    }
    
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            var response = await _mediator.Send(new BookQueryRequest());
            // Convert the query response to a list
            var list = await response.ToListAsync();
            // If there are items, return them with 200 OK
            if (list.Any())
                return Ok(list);
            // If no items found, return 204 No Content
            return NoContent();
        }
        catch (Exception exception)
        {
            // Log the exception
            _logger.LogError("BooksGet Exception: " + exception.Message);
            // Return 500 Internal Server Error with an error command response with message
            return StatusCode(StatusCodes.Status500InternalServerError, new CommandResponse(false, "An exception occured during BooksGet."));
        }
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        try
        {
            // Send a query request to get query response
            var response = await _mediator.Send(new BookQueryRequest());
            // Find the item with the given id
            var item = await response.SingleOrDefaultAsync(r => r.Id == id);
            // If item found, return it with 200 OK
            if (item is not null)
                return Ok(item);
            // If item not found, return 204 No Content
            return NoContent();
        }
        catch (Exception exception)
        {
            // Log the exception
            _logger.LogError("BooksGetById Exception: " + exception.Message);
            // Return 500 Internal Server Error with an error command response with message
            return StatusCode(StatusCodes.Status500InternalServerError, new CommandResponse(false, "An exception occured during UsersGetById."));
        }
    }
    
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Post(BookCreateRequest request)
    {
        try
        {
            // Check if the request model is valid through data annotations
            if (ModelState.IsValid)
            {
                // Send the create request
                var response = await _mediator.Send(request);
                // If creation is successful, return 200 OK with success command response
                if (response.IsSuccessful)
                {
                    //return CreatedAtAction(nameof(Get), new { id = response.Id }, response);
                    return Ok(response);
                }
                // If creation failed, add error command response message to model state
                ModelState.AddModelError("BooksPost", response.Message);
            }
            // Return 400 Bad Request with all data annotation validation error messages and the error command response message if added seperated by |
            return BadRequest(new CommandResponse(false, string.Join("|", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))));
        }
        catch (Exception exception)
        {
            // Log the exception
            _logger.LogError("BooksPost Exception: " + exception.Message);
            // Return 500 Internal Server Error with an error command response with message
            return StatusCode(StatusCodes.Status500InternalServerError, new CommandResponse(false, "An exception occured during UsersPost."));
        }
    }
    
    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Put(BookUpdateRequest request)
    {
        try
        {
            // Check if the request model is valid through data annotations
            if (ModelState.IsValid)
            {
                // Send the update request
                var response = await _mediator.Send(request);
                // If update is successful, return 200 OK with success command response
                if (response.IsSuccessful)
                {
                    //return NoContent();
                    return Ok(response);
                }
                // If update failed, add error command response message to model state
                ModelState.AddModelError("BooksPut", response.Message);
            }
            // Return 400 Bad Request with all data annotation validation error messages and the error command response message if added seperated by |
            return BadRequest(new CommandResponse(false, string.Join("|", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))));
        }
        catch (Exception exception)
        {
            // Log the exception
            _logger.LogError("BooksPut Exception: " + exception.Message);
            // Return 500 Internal Server Error with an error command response with message
            return StatusCode(StatusCodes.Status500InternalServerError, new CommandResponse(false, "An exception occured during UsersPut."));
        }
    }
    
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            // Send the delete request
            var response = await _mediator.Send(new BookDeleteRequest() { Id = id });
            // If delete is successful, return 200 OK with success command response
            if (response.IsSuccessful)
            {
                //return NoContent();
                return Ok(response);
            }
            // If delete failed, add error command response message to model state
            ModelState.AddModelError("BooksDelete", response.Message);
            // Return 400 Bad Request with the error command response message
            return BadRequest(new CommandResponse(false, string.Join("|", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))));
        }
        catch (Exception exception)
        {
            // Log the exception
            _logger.LogError("BooksDelete Exception: " + exception.Message);
            // Return 500 Internal Server Error with an error command response with message
            return StatusCode(StatusCodes.Status500InternalServerError, new CommandResponse(false, "An exception occured during UsersDelete."));
        }
    }
    
    [HttpPost("[action]")]
    public async Task<IActionResult> GetFiltered(BookQueryRequest request)
    {
        var response = await _mediator.Send(request);
        var list = await response.ToListAsync();
        if (list.Any())
            return Ok(list);
        return NoContent();
    }
}