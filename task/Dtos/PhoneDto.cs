namespace task.Dtos;

/// <summary>
/// DTO телефона терминала.
/// </summary>
public sealed class PhoneDto
{
    /// <summary>
    /// Номер телефона.
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// Комментарий
    /// </summary>
    public string? Comment { get; set; }
}
