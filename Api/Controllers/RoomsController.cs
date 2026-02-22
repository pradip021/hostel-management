using Microsoft.AspNetCore.Mvc;
using MediatR;
using HostelManagementSystem.Application.Rooms;
using HostelManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;


namespace HostelManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RoomsController : ControllerBase
{
    private readonly IMediator _mediator;
    public RoomsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Trainer,Student")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllRoomsQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Trainer,Student")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetRoomByIdQuery(id));
        return result is null ? NotFound() : Ok(result);
    }
    [HttpPost]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<IActionResult> Create([FromBody] CreateRoomCommand command)
    {
        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRoomCommand command)
    {
        if (id != command.Id) return BadRequest("ID mismatch");
        var success = await _mediator.Send(command);
        return success ? NoContent() : NotFound();
    }
    
        [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _mediator.Send(new DeleteRoomCommand(id));
        return success ? NoContent() : NotFound();
    }


    [HttpPost("{roomId}/assign-student/{studentId}")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<IActionResult> AssignStudent(int roomId,int studentId)
    {
        bool success = await _mediator.Send(new AssignStudentCommand(roomId, studentId));
        if (!success) return BadRequest("Assignment failed");
        return Ok();
    }
   [HttpPost("{roomId}/vacate-student/{studentId}")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<IActionResult> VacateStudent(int roomId, int studentId)
    {
        bool success = await _mediator.Send(new VacateStudentCommand(roomId, studentId));
        if (!success) return BadRequest("Vacate operation failed.");
        return Ok();
    }
}