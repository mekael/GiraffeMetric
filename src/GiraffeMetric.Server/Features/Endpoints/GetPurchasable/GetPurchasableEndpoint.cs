
using FastEndpoints;
using GiraffeMetric.Server.Data;

namespace GiraffeMetric.Server.Features.Endpoints.GetPurchasable;
public class GetPurchasableEndpoint(ApplicationDbContext _applicationDbContext) : Endpoint<GetPurchasableRequest, GetPurchasableResult>
{
    public override void Configure()
    {
        Get("/api/keystoneGetPurchasable.php");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetPurchasableRequest req, CancellationToken ct)
    {

        // this seems to work, need to figure out the concrete type and typeid differences?
        await Send.OkAsync(new()
        {
                success= true,
                     output = new List<GetPurchasableResultItem>()
                     {
                         new GetPurchasableResultItem()
                         {
                              ConcreteType ="/Keystone/CardSet/Bristle/Character/BristleSapShield",
                               Resource ="/Keystone/Skus/Champions/MarketChampionBristleSapWall",
                                Name ="/Keystone/Language/Characters/BristleSapShield",
                                 GameCredits =111,
                                  DiscountGameCredits =99,
                                   TypeId ="/Keystone/CardSet/Bristle/Character/BristleSapShield"
                         }
                     }
           
        });
    }
}