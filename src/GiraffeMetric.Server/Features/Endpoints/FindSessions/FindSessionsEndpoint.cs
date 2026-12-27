
using FastEndpoints;
using GiraffeMetric.Server.Data.World;
using GiraffeMetric.Server.Features.Shared;

namespace GiraffeMetric.Server.Features.Endpoints.FindSessions;

public class FindSessionsEndpoint(ApplicationDbContext _applicationDbContext) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Post("/api/keystoneFindSessions.php");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
                        this.Logger.LogInformation($"FindSessionsEndpoint \n\n\n\n {Utils.GetRequestObjectAsString(this.HttpContext)}");

/*
 {"buildId":1323695,"manifestHashCRC":3971697493,"gameModeId":8388608,"freePublic":{"$gte":1},"regionId":4,"eloRating":0,"enforceElo":true,"queryId":4}

*/
        FindSessionsRequest req = Utils.GetRequestObject<FindSessionsRequest>(this.HttpContext);
        req.AccountId = Query<string>("accountId", false);
        req.Nonce = Query<long>("nonce", false);


        await Send.OkAsync(new()
        {

        });
    }
}