namespace task.Models;

/// <summary>
/// Сущность терминала (офиса) в справочнике.
/// </summary>
public sealed class Office
{
    /// <summary>
    /// Уникальный идентификатор записи.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Внешний код терминала из источника данных.
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// Идентификатор города, к которому относится терминал.
    /// </summary>
    public int CityCode { get; set; }

    /// <summary>
    /// Уникальный идентификатор терминала.
    /// </summary>
    public string? Uuid { get; set; }

    /// <summary>
    /// Тип терминала.
    /// </summary>
    public OfficeType? Type { get; set; }

    /// <summary>
    /// Код страны расположения терминала.
    /// </summary>
    public string CountryCode { get; set; } = "RU";

    /// <summary>
    /// Географические координаты терминала.
    /// </summary>
    public Coordinates Coordinates { get; set; } = new();

    /// <summary>
    /// Регион терминала.
    /// </summary>
    public string? AddressRegion { get; set; }

    /// <summary>
    /// Город терминала.
    /// </summary>
    public string? AddressCity { get; set; }

    /// <summary>
    /// Улица терминала.
    /// </summary>
    public string? AddressStreet { get; set; }

    /// <summary>
    /// Номер дома в адресе терминала.
    /// </summary>
    public string? AddressHouseNumber { get; set; }

    /// <summary>
    /// Номер квартиры или помещения в адресе терминала.
    /// </summary>
    public int? AddressApartment { get; set; }

    /// <summary>
    /// Текстовое описание графика работы.
    /// </summary>
    public string WorkTime { get; set; } = string.Empty;

    /// <summary>
    /// Основной контактный телефон терминала.
    /// </summary>
    public Phone? Phones { get; set; }
}
