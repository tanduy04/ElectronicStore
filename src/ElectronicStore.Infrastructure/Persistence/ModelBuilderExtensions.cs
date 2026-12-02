using System.Linq.Expressions;
using ElectronicStore.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace ElectronicStore.Infrastructure.Persistence;

internal static class ModelBuilderExtensions
{
    private const string CurrentUtcTimeSql = "(sysutcdatetime())";

    /// <summary>Hides soft-deleted rows from every query. Use <c>IgnoreQueryFilters()</c> to see them.</summary>
    public static ModelBuilder ApplySoftDeleteQueryFilters(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in EntityTypesOf<ISoftDeletable>(modelBuilder))
        {
            var entity = Expression.Parameter(entityType.ClrType, "entity");
            var isNotDeleted = Expression.Not(Expression.Property(entity, nameof(ISoftDeletable.IsDeleted)));
            entityType.SetQueryFilter(Expression.Lambda(isNotDeleted, entity));
        }

        return modelBuilder;
    }

    /// <summary>
    /// Only rows that existed before the audit columns get the database default;
    /// new rows always get their time from <see cref="Interceptors.AuditableEntityInterceptor"/>.
    /// </summary>
    public static ModelBuilder ApplyAuditableDefaults(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in EntityTypesOf<IAuditable>(modelBuilder))
            entityType.FindProperty(nameof(IAuditable.CreatedAt))!.SetDefaultValueSql(CurrentUtcTimeSql);

        return modelBuilder;
    }

    private static IEnumerable<IMutableEntityType> EntityTypesOf<TContract>(ModelBuilder modelBuilder) =>
        modelBuilder.Model.GetEntityTypes().Where(t => typeof(TContract).IsAssignableFrom(t.ClrType));
}
