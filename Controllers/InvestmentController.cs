using Microsoft.AspNetCore.Mvc;
using InvestmentReturnService.Models;
using InvestmentReturnService.Services;

namespace InvestmentReturnService.Controllers;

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

    // 1. POST: обычный расчет доходности
    [HttpPost("calculate")]
    public async Task<IActionResult> Calculate([FromBody] InvestmentParams parameters)
    {
        try
        {
            // Если инфляция не передана, идем в ЦБ
            if (parameters.ExpectedInflation == 0)
            {
                parameters.ExpectedInflation = await _inflationClient.GetExpectedInflationAsync();
            }

            var report = _calcService.Calculate(parameters);
            return Ok(report);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("calculate-from-rental")]
    public async Task<IActionResult> CalculateFromRental([FromBody] InvestmentParams parameters)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(parameters.RentalReportId))
            {
                return BadRequest(new { error = "Не передан id_расчета из первого сервиса" });
            }

            // 1. Запрашиваем готовый доход у первого сервиса по ID
            var response = await _httpClient.GetAsync($"/api/rental/income/{parameters.RentalReportId}");

            if (!response.IsSuccessStatusCode)
            {
                return BadRequest(new { error = "Не удалось получить доход по указанному ID из Сервиса №1" });
            }

            var incomeData = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
            decimal annualIncome = incomeData.GetProperty("annual_income").GetDecimal();

            // 2. Подставляем доход и считаем окупаемость
            parameters.AnnualIncome = annualIncome;

            if (parameters.ExpectedInflation == 0)
            {
                parameters.ExpectedInflation = await _inflationClient.GetExpectedInflationAsync();
            }

            var report = _calcService.Calculate(parameters);

            return Ok(new
            {
                service1_income = annualIncome, // Показываем, сколько взяли из 1-го сервиса
                result = report
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}