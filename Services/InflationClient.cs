using System.Xml;
using System.Xml.Linq;
using System.Globalization;

namespace InvestmentReturnService.Services;

public class InflationClient
{
    private readonly HttpClient _httpClient;

    public InflationClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<decimal> GetExpectedInflationAsync()
    {
        try
        {
            // SOAP-запрос к ЦБ РФ за инфляцией
            var soapEnvelope = @"<?xml version=""1.0"" encoding=""utf-8""?>
<soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" 
               xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" 
               xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
  <soap:Body>
    <InflationXML xmlns=""http://web.cbr.ru/"">
      <DateFrom>" + DateTime.Now.AddMonths(-3).ToString("yyyy-MM-dd") + @"</DateFrom>
      <DateTo>" + DateTime.Now.ToString("yyyy-MM-dd") + @"</DateTo>
    </InflationXML>
  </soap:Body>
</soap:Envelope>";

            var content = new StringContent(soapEnvelope, System.Text.Encoding.UTF8, "text/xml");
            content.Headers.Add("SOAPAction", "http://web.cbr.ru/InflationXML");

            var response = await _httpClient.PostAsync("https://www.cbr.ru/secinfo/secinfo.asmx", content);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"[ЦБ РФ] Ошибка HTTP: {response.StatusCode}");
                return 7.0m; // fallback — таргет ЦБ
            }

            var xml = await response.Content.ReadAsStringAsync();

            // Ищем значение инфляции в ответе
            // Структура ответа может содержать теги с инфляцией
            var doc = XDocument.Parse(xml);

            // Ищем последний элемент, содержащий "Inflation" или "Value" с числом
            var inflationElement = doc.Descendants()
                .Where(x => x.Name.LocalName.Contains("Inflation") || x.Name.LocalName.Contains("Value"))
                .Where(x => !string.IsNullOrWhiteSpace(x.Value))
                .LastOrDefault();

            if (inflationElement != null)
            {
                // Пытаемся извлечь число (может быть с запятой или точкой)
                var rawValue = inflationElement.Value.Trim();
                // Если это сложная строка, ищем последнее число
                var match = System.Text.RegularExpressions.Regex.Match(rawValue, @"[\d]+[.,]?[\d]*");
                if (match.Success && decimal.TryParse(match.Value.Replace(',', '.'),
                    NumberStyles.Any, CultureInfo.InvariantCulture, out var inflation))
                {
                    Console.WriteLine($"[ЦБ РФ] Получена инфляция: {inflation}%");
                    return inflation;
                }
            }

            Console.WriteLine("[ЦБ РФ] Не удалось извлечь инфляцию из ответа, используем таргет 4%");
            return 4.0m;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ЦБ РФ] Ошибка: {ex.Message}, используем таргет 4%");
            return 4.0m;
        }
    }
}