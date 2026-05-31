using MediatR;
using YFM.Application.Common.Models;
using YFM.Domain.Entities.Organization;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Departments.Commands;

public record DeleteDepartmentCommand(long Id) : IRequest<Result>;

public class DeleteDepartmentHandler(IRepository<Department> repo)
    : IRequestHandler<DeleteDepartmentCommand, Result>
{
    public async Task<Result> Handle(DeleteDepartmentCommand cmd, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"部门 {cmd.Id} 不存在");

        var hasChildren = repo.AsQueryable().Any(d => d.ParentId == cmd.Id);
        if (hasChildren) return Result.Fail("该部门下存在子部门，无法删除");

        await repo.DeleteAsync(entity, ct);
        return Result.Ok("删除成功");
    }
}
