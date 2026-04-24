using System.Text.Json.Serialization;

namespace task.Models;

/// <summary>
/// Контактный телефон терминала.
/// </summary>
public sealed class Phone
{
    /// <summary>
    /// Уникальный идентификатор.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификатор связанного терминала.
    /// </summary>
    public int OfficeId { get; set; }

    /// <summary>
    /// Номер телефона.
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Дополнительная информация по телефону.
    /// </summary>
    public string? Additional { get; set; }

    /// <summary>
    /// Навигационное свойство к терминалу.
    /// </summary>
    [JsonIgnore]
    public Office Office { get; set; } = null!;
}
