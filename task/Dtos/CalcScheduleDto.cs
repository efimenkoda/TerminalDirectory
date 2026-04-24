namespace task.Dtos;

/// <summary>
/// DTO графика работы терминала.
/// </summary>
public sealed class CalcScheduleDto
{
    /// <summary>
    /// График выдачи/приема в текстовом виде.
    /// </summary>
    public string? Derival { get; set; }
}
