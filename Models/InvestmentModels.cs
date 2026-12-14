using System.Text.Json.Serialization;

namespace InvestmentReturnService.Models;

/// <summary>
/// Параметры для расчёта доходности инвестиций в недвижимость.
/// </summary>
public class InvestmentParams
{
    /// <summary>Стоимость покупки объекта недвижимости, руб.</summary>
    [JsonPropertyName("стоимость_покупки")]
    public decimal PurchasePrice { get; set; }

    /// <summary>Затраты на ремонт, руб.</summary>
    [JsonPropertyName("затраты_на_ремонт")]
    public decimal RepairCost { get; set; }

    /// <summary>Затраты на оформление сделки, руб.</summary>
    [JsonPropertyName("затраты_на_оформление")]
    public decimal RegistrationCost { get; set; }

    /// <summary>Годовой доход после налога, руб. (можно передать вручную или получить по ID из Сервиса №1).</summary>
    [JsonPropertyName("годовой_доход")]
    public decimal AnnualIncome { get; set; }

    /// <summary>Ожидаемая инфляция, %. Если 0 — сервис запросит актуальные данные у ЦБ РФ.</summary>
    [JsonPropertyName("ожидаемая_инфляция_процент")]
    public decimal ExpectedInflation { get; set; }

    /// <summary>ID расчёта из Сервиса №1 (используется в методе calculate-from-rental).</summary>
    [JsonPropertyName("id_расчета")]
    public string? RentalReportId { get; set; }
}

/// <summary>
/// Отчёт о доходности инвестиций.
/// </summary>
public class InvestmentReturnReport
{
    /// <summary>Суммарные первоначальные вложения, руб.</summary>
    [JsonPropertyName("суммарные_вложения")]
    public decimal TotalInvestment { get; set; }

    /// <summary>Номинальная годовая доходность, %.</summary>
    [JsonPropertyName("номинальная_доходность_процент")]
    public decimal NominalYield { get; set; }

    /// <summary>Реальная годовая доходность с учётом инфляции, %.</summary>
    [JsonPropertyName("реальная_доходность_процент")]
    public decimal RealYield { get; set; }

    /// <summary>Простой срок окупаемости, лет.</summary>
    [JsonPropertyName("срок_окупаемости_лет")]
    public decimal PaybackYears { get; set; }

    /// <summary>Текстовая интерпретация результата.</summary>
    [JsonPropertyName("интерпретация")]
    public string Interpretation { get; set; } = string.Empty;
}

/// <summary>Ответ метода calculate-from-rental: доход из Сервиса №1 и итоговый отчёт.</summary>
public class RentalBasedInvestmentResponse
{
    /// <summary>Годовой доход, полученный из Сервиса №1, руб.</summary>
    [JsonPropertyName("service1_income")]
    public decimal Service1Income { get; set; }

    /// <summary>Итоговый отчёт о доходности инвестиций.</summary>
    [JsonPropertyName("result")]
    public InvestmentReturnReport Result { get; set; } = new();
}

/// <summary>Ответ проверки работоспособности сервиса.</summary>
public class HealthResponse
{
    /// <summary>Статус сервиса.</summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
}

/// <summary>Ответ с сообщением об ошибке.</summary>
public class ErrorResponse
{
    /// <summary>Текст ошибки.</summary>
    [JsonPropertyName("error")]
    public string Error { get; set; } = string.Empty;
}