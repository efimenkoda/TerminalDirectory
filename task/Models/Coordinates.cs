namespace task.Models;

/// <summary>
/// Координаты расположения терминала.
/// </summary>
public sealed class Coordinates
{
    /// <summary>
    /// Широта местоположения терминала.
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// Долгота местоположения терминала.
    /// </summary>
    public double Longitude { get; set; }
}
