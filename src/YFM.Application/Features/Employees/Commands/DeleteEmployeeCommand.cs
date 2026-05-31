using MediatR;
using YFM.Application.Common.Models;
using YFM.Domain.Entities.Organization;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Employees.Commands;

public record DeleteEmployeeCommand(long Id) : IRequest<Result>;

public class DeleteEmployeeHandler(IRepository<Employee> repo)
    : IRequestHandler<DeleteEmployeeCommand, Result>
{
    public async Task<Result> Handle(DeleteEmployeeCommand cmd, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"员工 {cmd.Id} 不存在");
        await repo.DeleteAsync(entity, ct);
        return Result.Ok("删除成功");
    }
}
