namespace task.Dtos;

/// <summary>
/// DTO терминала из файла справочника.
/// </summary>
public sealed class TerminalDto
{
    /// <summary>
    /// Идентификатор терминала.
    /// </summary>
    public string? Id { get; set; }

    /// <summary>
    /// Адрес терминала.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Широта терминала.
    /// </summary>
    public string? Latitude { get; set; }

    /// <summary>
    /// Долгота терминала.
    /// </summary>
    public string? Longitude { get; set; }

    /// <summary>
    /// Признак ПВЗ.
    /// </summary>
    public bool IsPVZ { get; set; }

    /// <summary>
    /// Признак офиса/склада.
    /// </summary>
    public bool IsOffice { get; set; }

    /// <summary>
    /// График работы терминала.
    /// </summary>
    public CalcScheduleDto? CalcSchedule { get; set; }

    /// <summary>
    /// Телефоны терминала.
    /// </summary>
    public List<PhoneDto>? Phones { get; set; }
}
