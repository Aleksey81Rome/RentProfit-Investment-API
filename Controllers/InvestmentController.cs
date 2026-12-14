using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using InvestmentReturnService.Models;
using InvestmentReturnService.Services;

namespace InvestmentReturnService.Controllers;

/// <summary>
/// Контроллер микросервиса №2 — расчёт доходности инвестиций в недвижимость.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class InvestmentController : ControllerBase
{
    private readonly InvestmentCalculatorService _calcService;
    private readonly InflationClient _inflationClient;
    private readonly HttpClient _httpClient;

    public InvestmentController(
        InvestmentCalculatorService calcService,
        InflationClient inflationClient,
        IHttpClientFactory httpClientFactory)
    {
        _calcService = calcService;
        _inflationClient = inflationClient;
        _httpClient = httpClientFactory.CreateClient("RentalService");
    }

    /// <summary>
    /// Рассчитывает доходность инвестиций по заданным параметрам.
    /// </summary>
    /// <remarks>
    /// Пользователь самостоятельно задаёт годовой доход. Если ожидаемая инфляция не указана (0),
    /// сервис автоматически запрашивает актуальные данные об инфляции у API ЦБ РФ.
    /// </remarks>
    /// <param name="parameters">Параметры: стоимость покупки, ремонт, оформление, годовой доход, инфляция.</param>
    /// <returns>Отчёт о доходности: суммарные вложения, номинальная и реальная доходность, срок окупаемости.</returns>
    /// <response code="200">Расчёт выполнен успешно.</response>
    /// <response code="400">Некорректные входные данные.</response>
    [HttpPost("calculate")]
    [ProducesResponseType(typeof(InvestmentReturnReport), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Calculate([FromBody] InvestmentParams parameters)
    {
        try
        {
            if (parameters.ExpectedInflation == 0)
            {
                parameters.ExpectedInflation = await _inflationClient.GetExpectedInflationAsync();
            }

            var report = _calcService.Calculate(parameters);
            return Ok(report);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse { Error = ex.Message });
        }
    }

    /// <summary>
    /// Рассчитывает доходность инвестиций, автоматически получив годовой доход из Сервиса №1 по ID.
    /// </summary>
    /// <remarks>
    /// Сервис обращается к первому микросервису (RentalIncomeService) по переданному ID расчёта
    /// и получает готовое значение годового дохода после налога. После этого рассчитывается
    /// доходность и срок окупаемости.
    /// </remarks>
    /// <param name="parameters">Параметры инвестиций и ID расчёта из Сервиса №1.</param>
    /// <returns>Годовой доход, полученный из Сервиса №1, и итоговый отчёт о доходности.</returns>
    /// <response code="200">Расчёт выполнен успешно.</response>
    /// <response code="400">Не передан ID или Сервис №1 недоступен.</response>
    [HttpPost("calculate-from-rental")]
    [ProducesResponseType(typeof(RentalBasedInvestmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CalculateFromRental([FromBody] InvestmentParams parameters)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(parameters.RentalReportId))
            {
                return BadRequest(new ErrorResponse { Error = "Не передан id_расчета из первого сервиса" });
            }

            var response = await _httpClient.GetAsync($"/api/rental/income/{parameters.RentalReportId}");
            if (!response.IsSuccessStatusCode)
            {
                return BadRequest(new ErrorResponse { Error = "Не удалось получить доход по указанному ID из Сервиса №1" });
            }

            var incomeData = await response.Content.ReadFromJsonAsync<JsonElement>();
            decimal annualIncome = incomeData.GetProperty("annual_income").GetDecimal();

            parameters.AnnualIncome = annualIncome;

            if (parameters.ExpectedInflation == 0)
            {
                parameters.ExpectedInflation = await _inflationClient.GetExpectedInflationAsync();
            }

            var report = _calcService.Calculate(parameters);

            return Ok(new RentalBasedInvestmentResponse
            {
                Service1Income = annualIncome,
                Result = report
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponse { Error = ex.Message });
        }
    }

    /// <summary>
    /// Проверка работоспособности сервиса.
    /// </summary>
    /// <returns>Статус сервиса.</returns>
    /// <response code="200">Сервис доступен.</response>
    [HttpGet("health")]
    [ProducesResponseType(typeof(HealthResponse), StatusCodes.Status200OK)]
    public IActionResult Health()
    {
        return Ok(new HealthResponse { Status = "Сервис №2 работает" });
    }
}