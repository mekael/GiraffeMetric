
using FastEndpoints;
using GiraffeMetric.Server.Data.World;
using GiraffeMetric.Server.Features.Shared;

namespace GiraffeMetric.Server.Features.Endpoints.ENDPOINT_FINAL_NAMESPACE;

public class ENDPOINT_NAMEEndpoint(ApplicationDbContext _applicationDbContext) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Post("ENDPOINT_URI");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        ENDPOINT_NAMERequest req = Utils.GetRequestObject<ENDPOINT_NAMERequest>(this.HttpContext);
        req.AccountId = Query<string>("accountId");
        req.Nonce = Query<long>("nonce");


        await Send.OkAsync(new()
        {

        });
    }
}