using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Users.APP.Features.Groups;

namespace Users.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class GroupsController : ControllerBase
    {
        private readonly IMediator _mediator;
        
        public GroupsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        
        [HttpGet] 
        public async Task<IActionResult> Get()
        {
            
            var query = await _mediator.Send(new GroupQueryRequest());
            
            var list = await query.ToListAsync();
            
            return Ok(list);
            
        }
        
        [HttpGet("{id}")] 
        public async Task<IActionResult> Get(int id)
        {
            var query = await _mediator.Send(new GroupQueryRequest());
            
            var item = await query.SingleOrDefaultAsync(groupResponse => groupResponse.Id == id);
            
            if (item is null)
                return NotFound();
            
            return Ok(item);
        }
        
        [HttpPost] // post route: /Groups
        [Authorize(Roles = "Admin")] // Only authenticated users with role Admin can execute this action.
                                     // Overrides the Authorize defined for the controller.
        public async Task<IActionResult> Post(GroupCreateRequest request)
        {
            // Check if the incoming request model passes validations through data annotations.
            if (ModelState.IsValid)
            {
                // Send the creation request to MediatR, which will route it to the appropriate handler (GroupCreateHandler).
                var response = await _mediator.Send(request);

                // If the group was created successfully
                if (response.IsSuccessful)
                {
                    // Way 1: return HTTP 200 OK with the success command response.
                    //return Ok(response);
                    // Way 2: return HTTP 201 Created with the location of the new group and the success command response.
                    return CreatedAtAction(nameof(Get), new { id = response.Id }, response);
                }

                // If the creation failed due to business logic (e.g., duplicate title), return HTTP 400 Bad Request with the command response.
                return BadRequest(response);
            }

            // If the model state is invalid, return HTTP 400 Bad Request with validation error details.
            return BadRequest(ModelState);
        }
        
        [HttpPut] // put route: /Groups
        [Authorize(Roles = "Admin")] // Only authenticated users with role Admin can execute this action.
                                     // Overrides the Authorize defined for the controller.
        public async Task<IActionResult> Put(GroupUpdateRequest request)
        {
            // Check if the incoming request model passes validations through data annotations.
            if (ModelState.IsValid)
            {
                // Send the update request to MediatR, which will route it to the appropriate handler (GroupUpdateHandler).
                var response = await _mediator.Send(request);

                // If the group was updated successfully
                if (response.IsSuccessful)
                {
                    
                    return NoContent();
                }
                
                return BadRequest(response);
            }
            
            return BadRequest(ModelState);
        }
                                     
        [HttpDelete("{id}")] 
        [Authorize(Roles = "Admin")] 
                                     
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _mediator.Send(new GroupDeleteRequest() { Id = id });
           
            if (response.IsSuccessful)
            {
               
                return NoContent(); 
            }
           
            return BadRequest(response);
        }
    }
}