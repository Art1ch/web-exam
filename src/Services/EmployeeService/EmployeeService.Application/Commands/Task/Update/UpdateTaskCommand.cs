using EmployeeService.Core.Enums;
using MediatR;

namespace EmployeeService.Application.Commands.Task.Update;

public sealed record UpdateTaskCommand(
    int Id,
    int EmployeeId,
    string Name,
    string Description,
    TaskState TaskState
) : IRequest<UpdateTaskCommandResult>;
