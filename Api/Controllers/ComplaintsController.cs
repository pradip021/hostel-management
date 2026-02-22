using Microsoft.AspNetCore.Mvc;
using MediatR;
using HostelManagementSystem.Application.Complaints;
using Microsoft.AspNetCore.Authorization;
using HostelManagementSystem.Application.Rooms;

namespace HostelManagementSystem.Api.Controllers;

[Authorize(Roles = "Admin,Trainer,Student")]
[ApiController]
[Route("api/[controller]")]
public class ComplaintsController : ControllerBase
{
    private readonly IMediator _mediator;
    public ComplaintsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Trainer,Student")]
    public async Task<IActionResult> GetAll([FromQuery] int? studentId)
    {

        if (studentId.HasValue)
        {
            var result = await _mediator.Send(new GetComplaintsByStudentIdQuery(studentId.Value));
            return Ok(result);
        }
        var complaints = await _mediator.Send(new GetAllComplaintQuery());
        return Ok(complaints);
    }


    //  [HttpGet("{id}")]
    //     public async Task<IActionResult> GetById(int id)
    //     {
    //         var result = await _mediator.Send(new GetComplaintByIdQuery(id));
    //         return result is null ? NotFound() : Ok(result);
    //     }
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Trainer,Student")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetComplaintByIdQuery(id));
        return result is null ? NotFound() : Ok(result);
    }
    [HttpPost]
    [Authorize(Roles = "Admin,Trainer,Student")]
    public async Task<IActionResult> Create([FromBody] CreateComplaintCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    [HttpPut("{id}/status")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateComplaintStatusCommand command)
    {
        if (id != command.Id) return BadRequest("ID Mismatch");
        var result = await _mediator.Send(command);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Trainer")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _mediator.Send(new DeleteComplaintCommand(id));
        return ok ? NoContent() : NotFound();
    }

}
