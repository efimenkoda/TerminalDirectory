namespace task.Dtos;

/// <summary>
/// DTO терминалов города.
/// </summary>
public sealed class TerminalsDto
{
    /// <summary>
    /// Коллекция терминалов города.
    /// </summary>
    public List<TerminalDto>? Terminal { get; set; }
}
