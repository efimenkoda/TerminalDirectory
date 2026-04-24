using System.Reflection;
using Microsoft.EntityFrameworkCore;
using task.Models;

namespace task.Data;

/// <summary>
/// Контекст базы данных справочника терминалов.
/// </summary>
public sealed class DellinDictionaryDbContext(DbContextOptions<DellinDictionaryDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Сущность терминала в справочнике
    /// </summary>
    public DbSet<Office> Offices => Set<Office>();

    /// <summary>
    /// Телефон терминала
    /// </summary>
    public DbSet<Phone> Phones => Set<Phone>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
