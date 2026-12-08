using FraudEngine.Domain.Entities;
using FraudEngine.Domain.Enums;
using FraudEngine.Infrastructure.Risk;

namespace FraudEngine.Application.Tests;

public class TransactionVelocityRiskRuleTests
{
    [Theory]
    [InlineData(0, 0, TransactionStatus.Approved)]
    [InlineData(1, 0, TransactionStatus.Approved)]
    [InlineData(2, 60, TransactionStatus.ManualReview)]
    [InlineData(4, 60, TransactionStatus.ManualReview)]
    public void Evaluate_should_score_based_on_recent_transaction_count(
        int recentTransactionCount,
        int expectedScore,
        TransactionStatus expectedStatus)
    {
        var transaction = new Transaction(
            "external-123",
            "user-123",
            100m,
            "BRL",
            "127.0.0.1",
            "device-abc",
            "Aracaju");

        var rule = new TransactionVelocityRiskRule();

        var result = rule.Evaluate(transaction, recentTransactionCount);
        transaction.UpdateTransactionStatus(result.Score);

        Assert.Equal(expectedScore, result.Score);
        Assert.Equal(expectedStatus, transaction.Status);
    }
}