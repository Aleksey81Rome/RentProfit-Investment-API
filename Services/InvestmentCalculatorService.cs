using InvestmentReturnService.Models;

namespace InvestmentReturnService.Services;

public class InvestmentCalculatorService
{
    public InvestmentReturnReport Calculate(InvestmentParams p)
    {
        if (p.PurchasePrice <= 0) throw new ArgumentException("Стоимость покупки должна быть больше нуля");
        if (p.AnnualIncome < 0) throw new ArgumentException("Годовой доход не может быть отрицательным");

        decimal totalInvest = p.PurchasePrice + p.RepairCost + p.RegistrationCost;

        // Считаем проценты
        decimal nominalYield = Math.Round((p.AnnualIncome / totalInvest) * 100m, 2);
        decimal realYield = Math.Round(nominalYield - p.ExpectedInflation, 2);

        decimal payback = p.AnnualIncome > 0 ? Math.Round(totalInvest / p.AnnualIncome, 1) : 0;

        string text = $"Вложение окупается за ~{payback} лет. ";
        if (realYield < 0)
            text += "Внимание: реальная доходность отрицательная (инфляция выше доходности).";
        else
            text += $"Реальная доходность: {realYield}%.";

        return new InvestmentReturnReport
        {
            TotalInvestment = totalInvest,
            NominalYield = nominalYield,
            RealYield = realYield,
            PaybackYears = payback,
            Interpretation = text
        };
    }
}