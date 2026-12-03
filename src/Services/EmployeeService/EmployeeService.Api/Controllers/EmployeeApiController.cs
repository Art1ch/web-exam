using EmployeeService.Application.Commands.Employee.Create;
using EmployeeService.Application.Commands.Employee.Delete;
using EmployeeService.Application.Commands.Employee.Update;
using EmployeeService.Application.Queries.Employee.Get;
using EmployeeService.Application.Queries.Employee.GetEntities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeService.Api.Controllers;

[Authorize]
[Route("api/v1/employees")]
[ApiController]
public sealed class EmployeeApiController(
    ISender sender
) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GetEmployeeEntitiesQueryResult>> Get([FromRoute] int id)
    {
        var query = new GetEmployeeQuery(id);

        var queryResult = await sender.Send(query);

        if (queryResult == null)
            return NotFound();

        return Ok(queryResult);
    }

    [HttpGet]
    public async Task<ActionResult<GetEmployeeEntitiesQueryResult>> GetEntities([FromQuery] GetEmployeeEntitiesQuery query)
    {
        var queryResult = await sender.Send(query);

        return Ok(queryResult);
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CreateEmployeeCommand command)
    {
        await sender.Send(command);

        return Created();
    }

    [HttpPatch("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateEmployeeCommand command)
    {
        if (id != command.Id)
            return BadRequest();

        await sender.Send(command);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete([FromRoute] int id)
    {
        var command = new DeleteEmployeeCommand(id);

        await sender.Send(command);

        return NoContent();
    }
}
