using System.Text.Json.Serialization;

namespace InvestmentReturnService.Models;

public class InvestmentParams
{
    [JsonPropertyName("стоимость_покупки")]
    public decimal PurchasePrice { get; set; }

    [JsonPropertyName("затраты_на_ремонт")]
    public decimal RepairCost { get; set; }

    [JsonPropertyName("затраты_на_оформление")]
    public decimal RegistrationCost { get; set; }

    [JsonPropertyName("годовой_доход")]
    public decimal AnnualIncome { get; set; }

    [JsonPropertyName("ожидаемая_инфляция_процент")]
    public decimal ExpectedInflation { get; set; }

    [JsonPropertyName("id_расчета")]
    public string? RentalReportId { get; set; }
}

public class InvestmentReturnReport
{
    [JsonPropertyName("суммарные_вложения")]
    public decimal TotalInvestment { get; set; }

    [JsonPropertyName("номинальная_доходность_процент")]
    public decimal NominalYield { get; set; }

    [JsonPropertyName("реальная_доходность_процент")]
    public decimal RealYield { get; set; }

    [JsonPropertyName("срок_окупаемости_лет")]
    public decimal PaybackYears { get; set; }

    [JsonPropertyName("интерпретация")]
    public string Interpretation { get; set; } = string.Empty;
}