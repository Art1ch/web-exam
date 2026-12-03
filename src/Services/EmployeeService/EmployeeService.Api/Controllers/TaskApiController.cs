using EmployeeService.Application.Commands.Task.Create;
using EmployeeService.Application.Commands.Task.Delete;
using EmployeeService.Application.Commands.Task.Update;
using EmployeeService.Application.Queries.Task.Get;
using EmployeeService.Application.Queries.Task.GetEntities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeService.Api.Controllers;

[Authorize]
[Route("api/v1/tasks")]
[ApiController]
public sealed class TaskApiController(
    ISender sender
) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GetTaskEntitiesQueryResult>> Get([FromRoute] int id)
    {
        var query = new GetTaskQuery(id);

        var queryResult = await sender.Send(query);

        if (queryResult == null)
            return NotFound();

        return Ok(queryResult);
    }

    [HttpGet]
    public async Task<ActionResult<GetTaskEntitiesQueryResult>> GetEntities([FromQuery] GetTaskEntitiesQuery query)
    {
        var queryResult = await sender.Send(query);

        return Ok(queryResult);
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CreateTaskCommand command)
    {
        await sender.Send(command);

        return Created();
    }

    [HttpPatch("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateTaskCommand command)
    {
        if (id != command.Id)
            return BadRequest();

        await sender.Send(command);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete([FromRoute] int id)
    {
        var command = new DeleteTaskCommand(id);

        await sender.Send(command);

        return NoContent();
    }
}