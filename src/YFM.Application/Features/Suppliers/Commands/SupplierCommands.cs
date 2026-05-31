using FluentValidation;
using MediatR;
using YFM.Application.Common.Models;
using YFM.Application.Features.Suppliers.DTOs;
using YFM.Domain.Entities.Commerce;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Suppliers.Commands;

public record CreateSupplierCommand(SupplierFormDto Dto) : IRequest<Result<long>>;

public class CreateSupplierValidator : AbstractValidator<CreateSupplierCommand>
{
    public CreateSupplierValidator()
    {
        RuleFor(x => x.Dto.Code).NotEmpty().MaximumLength(50).WithMessage("供应商编号不能为空");
        RuleFor(x => x.Dto.Name).NotEmpty().MaximumLength(200).WithMessage("供应商名称不能为空");
    }
}

public class CreateSupplierHandler(IRepository<Supplier> repo)
    : IRequestHandler<CreateSupplierCommand, Result<long>>
{
    public async Task<Result<long>> Handle(CreateSupplierCommand cmd, CancellationToken ct)
    {
        var dto = cmd.Dto;
        var entity = new Supplier
        {
            Code = dto.Code, Name = dto.Name,
            ContactName = dto.ContactName, Phone = dto.Phone,
            Address = dto.Address, Remark = dto.Remark,
        };
        await repo.AddAsync(entity, ct);
        return Result<long>.Ok(entity.Id, "创建成功");
    }
}

public record UpdateSupplierCommand(long Id, SupplierFormDto Dto) : IRequest<Result>;

public class UpdateSupplierHandler(IRepository<Supplier> repo)
    : IRequestHandler<UpdateSupplierCommand, Result>
{
    public async Task<Result> Handle(UpdateSupplierCommand cmd, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"供应商 {cmd.Id} 不存在");
        var dto = cmd.Dto;
        entity.Code = dto.Code; entity.Name = dto.Name;
        entity.ContactName = dto.ContactName; entity.Phone = dto.Phone;
        entity.Address = dto.Address; entity.Remark = dto.Remark;
        await repo.UpdateAsync(entity, ct);
        return Result.Ok("更新成功");
    }
}

public record DeleteSupplierCommand(long Id) : IRequest<Result>;
public class DeleteSupplierHandler(IRepository<Supplier> repo) : IRequestHandler<DeleteSupplierCommand, Result>
{
    public async Task<Result> Handle(DeleteSupplierCommand cmd, CancellationToken ct)
    {
        var e = await repo.GetByIdAsync(cmd.Id, ct) ?? throw new KeyNotFoundException($"供应商 {cmd.Id} 不存在");
        await repo.DeleteAsync(e, ct); return Result.Ok("删除成功");
    }
}

public record AuditSupplierCommand(long Id) : IRequest<Result>;
public class AuditSupplierHandler(IRepository<Supplier> repo) : IRequestHandler<AuditSupplierCommand, Result>
{
    public async Task<Result> Handle(AuditSupplierCommand cmd, CancellationToken ct)
    {
        var e = await repo.GetByIdAsync(cmd.Id, ct) ?? throw new KeyNotFoundException($"供应商 {cmd.Id} 不存在");
        e.Audit(); await repo.UpdateAsync(e, ct); return Result.Ok("审核成功");
    }
}

public record RejectSupplierCommand(long Id) : IRequest<Result>;
public class RejectSupplierHandler(IRepository<Supplier> repo) : IRequestHandler<RejectSupplierCommand, Result>
{
    public async Task<Result> Handle(RejectSupplierCommand cmd, CancellationToken ct)
    {
        var e = await repo.GetByIdAsync(cmd.Id, ct) ?? throw new KeyNotFoundException($"供应商 {cmd.Id} 不存在");
        e.Reject(); await repo.UpdateAsync(e, ct); return Result.Ok("弃审成功");
    }
}

public record EnableSupplierCommand(long Id) : IRequest<Result>;
public class EnableSupplierHandler(IRepository<Supplier> repo) : IRequestHandler<EnableSupplierCommand, Result>
{
    public async Task<Result> Handle(EnableSupplierCommand cmd, CancellationToken ct)
    {
        var e = await repo.GetByIdAsync(cmd.Id, ct) ?? throw new KeyNotFoundException($"供应商 {cmd.Id} 不存在");
        e.Enable(); await repo.UpdateAsync(e, ct); return Result.Ok("启用成功");
    }
}

public record DisableSupplierCommand(long Id) : IRequest<Result>;
public class DisableSupplierHandler(IRepository<Supplier> repo) : IRequestHandler<DisableSupplierCommand, Result>
{
    public async Task<Result> Handle(DisableSupplierCommand cmd, CancellationToken ct)
    {
        var e = await repo.GetByIdAsync(cmd.Id, ct) ?? throw new KeyNotFoundException($"供应商 {cmd.Id} 不存在");
        e.Disable(); await repo.UpdateAsync(e, ct); return Result.Ok("停用成功");
    }
}
