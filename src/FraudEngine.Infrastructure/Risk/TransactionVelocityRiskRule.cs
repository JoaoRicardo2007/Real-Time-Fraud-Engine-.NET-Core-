using FraudEngine.Application.Abstractions;
using FraudEngine.Domain.Entities;

namespace FraudEngine.Infrastructure.Risk;

public sealed class TransactionVelocityRiskRule : IRiskRule
{
    public RiskRuleResult Evaluate(
        Transaction transaction,
        int recentTransactionCount)
    {
        if (recentTransactionCount >= 2)
        {
            return new RiskRuleResult(
                "transaction-velocity",
                60,
                "Three or more transactions within five minutes.");
        }

        return new RiskRuleResult(
            "transaction-velocity",
            0,
            "Transaction frequency is within the expected range.");
    }
}