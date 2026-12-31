
using FastEndpoints;
using GiraffeMetric.Server.Data.World;

namespace GiraffeMetric.Server.Features.Endpoints.GetProfileInfo;

public class GetProfileInfoEndpoint(ApplicationDbContext _applicationDbContext, ILogger<GetProfileInfoEndpoint> logger) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Post("/api/keystoneGetProfileInfo.php");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
 
        this.Logger.LogInformation(Utils.GetRequestObjectAsString(this.HttpContext));
 
        GetProfileInfoRequest req = new GetProfileInfoRequest();
        var cat = Query<string>("queryId", false);
        req.AccountId = Query<string>("accountId", false);
        req.Nonce = Query<long>("nonce", false);


        await Send.OkAsync(new()
        {

        });
    }
}