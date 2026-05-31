using FluentValidation;
using MediatR;
using YFM.Application.Common.Models;
using YFM.Application.Features.Customers.DTOs;
using YFM.Domain.Entities.Commerce;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Customers.Commands;

// ── 新增 ──────────────────────────────────────────
public record CreateCustomerCommand(CustomerFormDto Dto) : IRequest<Result<long>>;

public class CreateCustomerValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerValidator()
    {
        RuleFor(x => x.Dto.OrgCode).NotEmpty().WithMessage("组织编号不能为空");
        RuleFor(x => x.Dto.Code).NotEmpty().MaximumLength(50).WithMessage("客户编号不能为空");
        RuleFor(x => x.Dto.Name).NotEmpty().MaximumLength(200).WithMessage("客户名称不能为空");
    }
}

public class CreateCustomerHandler(IRepository<Customer> repo)
    : IRequestHandler<CreateCustomerCommand, Result<long>>
{
    public async Task<Result<long>> Handle(CreateCustomerCommand cmd, CancellationToken ct)
    {
        var dto = cmd.Dto;
        var entity = new Customer
        {
            OrgCode = dto.OrgCode,
            OrgName = dto.OrgName,
            Code = dto.Code,
            Name = dto.Name,
            ContactName = dto.ContactName,
            Phone = dto.Phone,
            Address = dto.Address,
            Remark = dto.Remark,
        };
        await repo.AddAsync(entity, ct);
        return Result<long>.Ok(entity.Id, "创建成功");
    }
}

// ── 更新 ──────────────────────────────────────────
public record UpdateCustomerCommand(long Id, CustomerFormDto Dto) : IRequest<Result>;

public class UpdateCustomerHandler(IRepository<Customer> repo)
    : IRequestHandler<UpdateCustomerCommand, Result>
{
    public async Task<Result> Handle(UpdateCustomerCommand cmd, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"客户 {cmd.Id} 不存在");
        var dto = cmd.Dto;
        entity.OrgCode = dto.OrgCode;
        entity.OrgName = dto.OrgName;
        entity.Code = dto.Code;
        entity.Name = dto.Name;
        entity.ContactName = dto.ContactName;
        entity.Phone = dto.Phone;
        entity.Address = dto.Address;
        entity.Remark = dto.Remark;
        await repo.UpdateAsync(entity, ct);
        return Result.Ok("更新成功");
    }
}

// ── 删除 ──────────────────────────────────────────
public record DeleteCustomerCommand(long Id) : IRequest<Result>;

public class DeleteCustomerHandler(IRepository<Customer> repo)
    : IRequestHandler<DeleteCustomerCommand, Result>
{
    public async Task<Result> Handle(DeleteCustomerCommand cmd, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"客户 {cmd.Id} 不存在");
        await repo.DeleteAsync(entity, ct);
        return Result.Ok("删除成功");
    }
}

// ── 状态机 ────────────────────────────────────────
public record AuditCustomerCommand(long Id) : IRequest<Result>;
public class AuditCustomerHandler(IRepository<Customer> repo) : IRequestHandler<AuditCustomerCommand, Result>
{
    public async Task<Result> Handle(AuditCustomerCommand cmd, CancellationToken ct)
    {
        var e = await repo.GetByIdAsync(cmd.Id, ct) ?? throw new KeyNotFoundException($"客户 {cmd.Id} 不存在");
        e.Audit(); await repo.UpdateAsync(e, ct); return Result.Ok("审核成功");
    }
}

public record RejectCustomerCommand(long Id) : IRequest<Result>;
public class RejectCustomerHandler(IRepository<Customer> repo) : IRequestHandler<RejectCustomerCommand, Result>
{
    public async Task<Result> Handle(RejectCustomerCommand cmd, CancellationToken ct)
    {
        var e = await repo.GetByIdAsync(cmd.Id, ct) ?? throw new KeyNotFoundException($"客户 {cmd.Id} 不存在");
        e.Reject(); await repo.UpdateAsync(e, ct); return Result.Ok("弃审成功");
    }
}

public record EnableCustomerCommand(long Id) : IRequest<Result>;
public class EnableCustomerHandler(IRepository<Customer> repo) : IRequestHandler<EnableCustomerCommand, Result>
{
    public async Task<Result> Handle(EnableCustomerCommand cmd, CancellationToken ct)
    {
        var e = await repo.GetByIdAsync(cmd.Id, ct) ?? throw new KeyNotFoundException($"客户 {cmd.Id} 不存在");
        e.Enable(); await repo.UpdateAsync(e, ct); return Result.Ok("启用成功");
    }
}

public record DisableCustomerCommand(long Id) : IRequest<Result>;
public class DisableCustomerHandler(IRepository<Customer> repo) : IRequestHandler<DisableCustomerCommand, Result>
{
    public async Task<Result> Handle(DisableCustomerCommand cmd, CancellationToken ct)
    {
        var e = await repo.GetByIdAsync(cmd.Id, ct) ?? throw new KeyNotFoundException($"客户 {cmd.Id} 不存在");
        e.Disable(); await repo.UpdateAsync(e, ct); return Result.Ok("停用成功");
    }
}
