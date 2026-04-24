using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using task.Models;

namespace task.Data.Configurations;

/// <summary>
/// Конфигурация таблицы телефонов терминалов.
/// </summary>
public sealed class PhoneConfiguration : IEntityTypeConfiguration<Phone>
{
    /// <summary>
    /// Настраивает маппинг сущности телефона в базе данных.
    /// </summary>
    public void Configure(EntityTypeBuilder<Phone> builder)
    {
        builder.ToTable("phones");

        builder.HasKey(phone => phone.Id);
        builder.Property(phone => phone.PhoneNumber).HasMaxLength(128).IsRequired();
        builder.Property(phone => phone.Additional).HasMaxLength(512);
    }
}
