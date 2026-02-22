using Microsoft.AspNetCore.Mvc;
using MediatR;
using HostelManagementSystem.Application.Students;
using Microsoft.AspNetCore.Authorization;

namespace HostelManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public StudentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Trainer,Student")]
    public async Task<IActionResult> GetAll( )
    {
        var result = await _mediator.Send(new GetAllStudentQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Trainer,Student")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetStudentByIdQuery(id));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<IActionResult> Create([FromBody] CreateStudentCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentCommand command)
    {
        if (id != command.Id)
            return BadRequest("ID mismatch");

        // Validate RoomId (if provided) before attempting update to avoid FK violations
        if (command.RoomId.HasValue)
        {
            var room = await _mediator.Send(new HostelManagementSystem.Application.Rooms.GetRoomByIdQuery(command.RoomId.Value));
            if (room is null)
            {
                return BadRequest($"Invalid RoomId: {command.RoomId.Value}");
            }
        }

        var result = await _mediator.Send(command);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _mediator.Send(new DeleteStudentCommand(id));
        return success ? NoContent() : NotFound();
    }
}
