namespace PrintMindAI.Application.AI;

public interface IListingGenerator
{
    Task<AiResult<ListingResult>> GenerateAsync(ListingInput input, CancellationToken token);
}
