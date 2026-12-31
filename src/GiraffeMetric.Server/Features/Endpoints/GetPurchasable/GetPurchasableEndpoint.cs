
using FastEndpoints;
using GiraffeMetric.Server.Features.Managers;

namespace GiraffeMetric.Server.Features.Endpoints.GetPurchasable;

public class GetPurchasableEndpoint(PurchaeableItemManager purchaeableItemManager, ILogger<GetPurchasableEndpoint> logger) : Endpoint<GetPurchasableRequest, GetPurchasableResult>
{
    public override void Configure()
    {
        Get("/api/keystoneGetPurchasable.php");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetPurchasableRequest req, CancellationToken ct)
    {
        logger.LogInformation("Processing accountId {AccoundId} request for all purchaseable items", req.AccountId);
    
        //TODO: determine whether or not we need to filter the purchaseable list based on what the user already has or if that's done client side. 
        
        await Send.OkAsync(new()
        {
            success = true,
            output = purchaeableItemManager.GetAllPurchaseable()

        });
    }
}