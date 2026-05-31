using Microsoft.EntityFrameworkCore;
using YFM.Application.Common.Interfaces;
using YFM.Domain.Entities;
using YFM.Domain.Entities.AI;
using YFM.Domain.Entities.Commerce;
using YFM.Domain.Entities.MES;
using YFM.Domain.Entities.Organization;

namespace YFM.Infrastructure.Persistence;

/// <summary>应用数据库上下文，全局软删除 + 多租户过滤</summary>
public class AppDbContext(DbContextOptions<AppDbContext> options, ICurrentUser currentUser)
    : DbContext(options)
{
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<CodeReviewRecord> CodeReviewRecords => Set<CodeReviewRecord>();
    public DbSet<ProcessCard> ProcessCards => Set<ProcessCard>();
    public DbSet<ProductionTask> ProductionTasks => Set<ProductionTask>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // 全局软删除过滤
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType)) continue;

            var parameter = System.Linq.Expressions.Expression.Parameter(entityType.ClrType);
            var prop = System.Linq.Expressions.Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
            var filter = System.Linq.Expressions.Expression.Lambda(
                System.Linq.Expressions.Expression.Not(prop), parameter);
            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(filter);
        }
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.TenantCode = currentUser.TenantCode;
                    entry.Entity.CreateAt = now;
                    entry.Entity.CreateBy = currentUser.UserId;
                    entry.Entity.CreateName = currentUser.UserName;
                    entry.Entity.UpdateAt = now;
                    entry.Entity.UpdateBy = currentUser.UserId;
                    entry.Entity.UpdateName = currentUser.UserName;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdateAt = now;
                    entry.Entity.UpdateBy = currentUser.UserId;
                    entry.Entity.UpdateName = currentUser.UserName;
                    break;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
