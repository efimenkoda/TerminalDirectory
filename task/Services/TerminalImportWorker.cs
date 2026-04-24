using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using task.Data;
using task.Dtos;
using task.Models;

namespace task.Services;

/// <summary>
/// Фоновая служба ежедневного импорта справочника терминалов.
/// </summary>
public sealed class TerminalImportWorker(
    IServiceScopeFactory serviceScopeFactory,
    IWebHostEnvironment webHostEnvironment,
    IConfiguration configuration,
    ILogger<TerminalImportWorker> logger) : BackgroundService
{
    private const string MskTimeZoneId = "Russian Standard Time";
    private static readonly TimeOnly ScheduledStartTime = new(02, 00);
    private readonly bool _runOnStartup = configuration.GetValue<bool>("TerminalImport:RunOnStartup");
    private readonly JsonSerializerOptions _jsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Выполняет рабочий цикл службы и запускает импорт по расписанию.
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Сервис импорта терминалов запущен");

        if (_runOnStartup)
        {
            logger.LogInformation("Запущен немедленный импорт по флагу TerminalImport:RunOnStartup");
            await ImportTerminalsAsync(stoppingToken);
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var delayBeforeNextRun = GetDelayUntilNextRun(DateTimeOffset.UtcNow);
                logger.LogInformation("Следующий запуск импорта через {Delay}", delayBeforeNextRun);
                await Task.Delay(delayBeforeNextRun, stoppingToken);
                await ImportTerminalsAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                logger.LogInformation("Сервис импорта терминалов остановлен");
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Ошибка импорта: {ExceptionMessage}", exception.Message);
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }

    /// <summary>
    /// Выполняет корректную остановку фоновой службы.
    /// </summary>
    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Остановка сервиса импорта терминалов");
        await base.StopAsync(cancellationToken);
    }

    /// <summary>
    /// Вычисляет задержку до ближайшего запуска в 02:00 по МСК.
    /// </summary>
    private TimeSpan GetDelayUntilNextRun(DateTimeOffset utcNow)
    {
        var mskTimeZone = TimeZoneInfo.FindSystemTimeZoneById(MskTimeZoneId);
        var mskNow = TimeZoneInfo.ConvertTime(utcNow, mskTimeZone);
        var nextRunDate = mskNow.Date;

        if (mskNow.TimeOfDay >= ScheduledStartTime.ToTimeSpan())
        {
            nextRunDate = nextRunDate.AddDays(1);
        }

        var nextRunMsk = nextRunDate + ScheduledStartTime.ToTimeSpan();
        var nextRunUtc = TimeZoneInfo.ConvertTimeToUtc(nextRunMsk, mskTimeZone);
        var delayBeforeNextRun = nextRunUtc - utcNow;

        if (delayBeforeNextRun <= TimeSpan.Zero)
        {
            return TimeSpan.FromMinutes(1);
        }

        return delayBeforeNextRun;
    }

    /// <summary>
    /// Загружает файл справочника и импортирует данные в базу.
    /// </summary>
    private async Task ImportTerminalsAsync(CancellationToken cancellationToken)
    {
        var filePath = Path.Combine(webHostEnvironment.ContentRootPath, "files", "terminals.json");
        if (!File.Exists(filePath))
        {
            logger.LogWarning("Файл справочника не найден: {FilePath}", filePath);
            return;
        }

        await using var fileStream = File.OpenRead(filePath);
        var parsedRoot = await JsonSerializer.DeserializeAsync<TerminalsRootDto>(
            fileStream,
            _jsonSerializerOptions,
            cancellationToken);

        if (parsedRoot?.City is null || parsedRoot.City.Count == 0)
        {
            logger.LogWarning("Справочник пуст или не содержит городов");
            return;
        }

        var officesToImport = MapOffices(parsedRoot.City);
        logger.LogInformation("Загружено {Count} терминалов из JSON", officesToImport.Count);

        await using var scope = serviceScopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DellinDictionaryDbContext>();

        var oldCount = await dbContext.Offices.CountAsync(cancellationToken);
        if (oldCount > 0)
        {
            dbContext.Offices.RemoveRange(dbContext.Offices);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        logger.LogInformation("Удалено {OldCount} старых записей", oldCount);

        await dbContext.Offices.AddRangeAsync(officesToImport, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Сохранено {NewCount} новых терминалов", officesToImport.Count);
    }

    /// <summary>
    /// Преобразует города и терминалы из JSON в список сущностей офисов.
    /// </summary>
    private static List<Office> MapOffices(List<CityDto> cities)
    {
        var offices = new List<Office>(capacity: 10000);

        foreach (var city in cities)
        {
            if (city.Terminals?.Terminal is null || city.Terminals.Terminal.Count == 0)
            {
                continue;
            }

            foreach (var terminal in city.Terminals.Terminal)
            {
                var coordinates = new Coordinates
                {
                    Latitude = ParseDouble(terminal.Latitude),
                    Longitude = ParseDouble(terminal.Longitude)
                };

                var office = new Office
                {
                    Code = terminal.Id,
                    Uuid = terminal.Id,
                    CityCode = city.CityId ?? 0,
                    Type = ResolveOfficeType(terminal),
                    CountryCode = "RU",
                    Coordinates = coordinates,
                    AddressRegion = city.Name,
                    AddressCity = city.Name,
                    AddressStreet = terminal.Address,
                    AddressHouseNumber = ExtractHouseNumber(terminal.Address),
                    WorkTime = terminal.CalcSchedule?.Derival ?? string.Empty,
                    Phones = BuildPhone(terminal.Phones)
                };

                offices.Add(office);
            }
        }

        return offices;
    }

    /// <summary>
    /// Определяет тип офиса по признакам из JSON.
    /// </summary>
    private static OfficeType ResolveOfficeType(TerminalDto terminalDto)
    {
        if (terminalDto.IsPVZ)
        {
            return OfficeType.PVZ;
        }

        if (terminalDto.IsOffice)
        {
            return OfficeType.WAREHOUSE;
        }

        return OfficeType.POSTAMAT;
    }

    /// <summary>
    /// Создает сущность телефона из списка телефонов терминала.
    /// </summary>
    private static Phone? BuildPhone(List<PhoneDto>? phones)
    {
        var firstPhone = phones?.FirstOrDefault();
        if (firstPhone is null || string.IsNullOrWhiteSpace(firstPhone.Number))
        {
            return null;
        }

        return new Phone
        {
            PhoneNumber = firstPhone.Number,
            Additional = firstPhone.Comment
        };
    }

    /// <summary>
    /// Выделяет номер дома из адресной строки.
    /// </summary>
    private static string? ExtractHouseNumber(string? address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            return null;
        }

        var addressTokens = address.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        return addressTokens.LastOrDefault();
    }

    /// <summary>
    /// Парсит строковое число.
    /// </summary>
    private static double ParseDouble(string? value)
    {
        return double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedValue)
            ? parsedValue
            : 0;
    }

}
