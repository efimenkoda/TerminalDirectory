using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using task.Models;

namespace task.Data.Configurations;

/// <summary>
/// Конфигурация таблицы терминалов.
/// </summary>
public sealed class OfficeConfiguration : IEntityTypeConfiguration<Office>
{
    /// <summary>
    /// Настраивает маппинг сущности терминала в базе данных.
    /// </summary>
    public void Configure(EntityTypeBuilder<Office> builder)
    {
        builder.ToTable("offices");

        builder.HasKey(office => office.Id);

        builder.Property(office => office.Code).HasMaxLength(128);
        builder.Property(office => office.Uuid).HasMaxLength(128);
        builder.Property(office => office.CountryCode).HasMaxLength(8).IsRequired();
        builder.Property(office => office.AddressRegion).HasMaxLength(256);
        builder.Property(office => office.AddressCity).HasMaxLength(256);
        builder.Property(office => office.AddressStreet).HasMaxLength(256);
        builder.Property(office => office.AddressHouseNumber).HasMaxLength(64);
        builder.Property(office => office.WorkTime).HasMaxLength(2000).IsRequired();

        builder.HasIndex(office => new { office.AddressRegion, office.AddressCity });
        builder.HasIndex(office => office.CityCode);

        builder.OwnsOne(
            office => office.Coordinates,
            coordinatesBuilder =>
            {
                coordinatesBuilder.Property(coordinates => coordinates.Latitude).HasColumnName("latitude");
                coordinatesBuilder.Property(coordinates => coordinates.Longitude).HasColumnName("longitude");
            });

        builder.HasOne(office => office.Phones)
            .WithOne(phone => phone.Office)
            .HasForeignKey<Phone>(phone => phone.OfficeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
