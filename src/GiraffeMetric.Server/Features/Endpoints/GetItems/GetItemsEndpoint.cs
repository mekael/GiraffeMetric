
using FastEndpoints;
using GiraffeMetric.Server.Data.World;
using Microsoft.AspNetCore.Identity;
using GiraffeMetric.Server.Features.Shared;
using GiraffeMetric.Server.Data.World;

namespace GiraffeMetric.Server.Features.Endpoints.GetItems;

public class GetItemsEndpoint(ApplicationDbContext _applicationDbContext,  GiraffeMetricServerState giraffeMetricServerState) : Endpoint<GetItemsRequest, GetItemsResult>
{
     public override void Configure()
    {
        Get("api/keystoneGetItems.php");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetItemsRequest req, CancellationToken ct)
    {
        
        this.Logger.LogInformation("sdkjchasdkfjhskjsdhf");
        //TODO: figure out how we want to provide the user login rewards. 
        await Send.OkAsync( new GetItemsResult()
        {
                success = true, 
                 GameCredits = 999,
                items = new List<GetItemsResultItem>()
                {
                     new GetItemsResultItem()
                     {
                          AssetId= Random.Shared.GetHexString(24),
                           ConcreteType = "/Keystone/Game/KeystoneSku",
                           Resource="/Keystone/Skus/Champions/StarterPackBristle",
                            TypeId ="/Keystone/Skus/Champions/StarterPackBristle",
                             
                     }
                }
        });
    }
 

}
