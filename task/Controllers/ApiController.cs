using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using task.Data;
using task.Models;

namespace task.Controllers
{
    /// <summary>
    /// API для поиска терминалов и идентификаторов городов.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ApiController(DellinDictionaryDbContext dbContext) : ControllerBase
    {
        /// <summary>
        /// Ищет терминалы по названию города и области.
        /// </summary>
        [HttpGet("offices/search")]
        public async Task<ActionResult<IReadOnlyCollection<Office>>> SearchOfficesByCityAndRegion(
            [FromQuery] string city,
            [FromQuery] string region,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(city) || string.IsNullOrWhiteSpace(region))
            {
                return BadRequest("Параметры city и region обязательны.");
            }

            var offices = await dbContext.Offices
                .AsNoTracking()
                .Include(office => office.Phones)
                .Where(office =>
                    office.AddressCity != null &&
                    office.AddressRegion != null &&
                    office.AddressCity.ToLower() == city.ToLower() &&
                    office.AddressRegion.ToLower() == region.ToLower())
                .ToListAsync(cancellationToken);

            return Ok(offices);
        }

        /// <summary>
        /// Ищет идентификатор города по названию города и области.
        /// </summary>
        [HttpGet("city/search")]
        public async Task<ActionResult<int>> SearchCityIdByCityAndRegion(
            [FromQuery] string city,
            [FromQuery] string region,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(city) || string.IsNullOrWhiteSpace(region))
            {
                return BadRequest("Параметры city и region обязательны.");
            }

            var cityCode = await dbContext.Offices
                .AsNoTracking()
                .Where(office =>
                    office.AddressCity != null &&
                    office.AddressRegion != null &&
                    office.AddressCity.ToLower() == city.ToLower() &&
                    office.AddressRegion.ToLower() == region.ToLower())
                .Select(office => (int?)office.CityCode)
                .FirstOrDefaultAsync(cancellationToken);

            if (cityCode is null)
            {
                return NotFound();
            }

            return Ok(cityCode.Value);
        }
    }
}
