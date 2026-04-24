namespace task.Dtos;

/// <summary>
/// Корневой DTO для чтения JSON справочника.
/// </summary>
public sealed class TerminalsRootDto
{
    /// <summary>
    /// Список городов из справочника.
    /// </summary>
    public List<CityDto>? City { get; set; }
}
