using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.Application.Pricing.Commands.SaveCostCalculation;

public sealed class SaveCostCalculationCommandHandler(
    ICurrentUser user,
    IPricingRepository repository,
    ILogger<SaveCostCalculationCommandHandler> logger) : ICommandHandler<SaveCostCalculationCommand, CostSnapshot>
{
    public async Task<CostSnapshot> HandleAsync(SaveCostCalculationCommand command, CancellationToken token)
    {
        var cost = CostCalculator.Calculate(command.Input);
        await repository.CheckSourceAsync(user.UserId, command.Input, token);
        var result = new CostSnapshot(Guid.NewGuid(), user.UserId, DateTimeOffset.UtcNow, command.Input, cost);
        await repository.AddAsync(result, token);
        logger.LogInformation("SaveCostCalculation completed");
        return result;
    }
}
