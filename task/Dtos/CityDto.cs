namespace task.Dtos;

/// <summary>
/// DTO города из файла справочника.
/// </summary>
public sealed class CityDto
{
    /// <summary>
    /// Наименование города.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Идентификатор города.
    /// </summary>
    public int? CityId { get; set; }

    /// <summary>
    /// Терминалы города.
    /// </summary>
    public TerminalsDto? Terminals { get; set; }
}
