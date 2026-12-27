
using FastEndpoints;
using GiraffeMetric.Server.Data.World;
using GiraffeMetric.Server.Features.Shared;
using Microsoft.EntityFrameworkCore;

namespace GiraffeMetric.Server.Features.Endpoints.GetDecks;

public class GetDecksEndpoint(ApplicationDbContext _applicationDbContext, GiraffeMetricServerState giraffeMetricServerState) : Endpoint<GetDecksRequest, GetDecksResult>
{
    public override void Configure()
    {
        Get("api/keystoneGetDecks.php");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetDecksRequest req, CancellationToken ct)
    {
        var userId = giraffeMetricServerState.GetUserId(req.AccountId);
        if (userId == Guid.Empty)
        {
            await Send.ErrorsAsync(404);
            return;
        }

        List<Deck> decks = null;

        try
        {
            decks = _applicationDbContext.Decks.AsSplitQuery()
                                                    .Where(w => w.ApplicationUserId == userId)
                                                    .Include(i => i.Cards)
                                                    .ThenInclude(ti => ti.InventoryItem)
                                                    .ToList();
        }
        catch (Exception ex)
        {
            this.Logger.LogError(ex, "Exception while attempting to get decks for user {UserId}", userId);

            await this.Send.OkAsync(new()
            {
                success = false
            });
            return;
        }



        var deckResults = decks.Select(cat =>
        {
            return new GetDecksResultDeck()
            {
                character = cat.CharacterId,
                deckId = cat.ExternalDeckId,
                deckName = cat.DeckName,
                deckType = cat.DeckType,
                cards = cat.Cards.Select(s => s.InventoryItem.ExternalItemId).ToList()
            };
        }
        );
 
        await Send.OkAsync(new GetDecksResult()
        {
            success = true,
            decks =  deckResults
        }
        );
    }
}