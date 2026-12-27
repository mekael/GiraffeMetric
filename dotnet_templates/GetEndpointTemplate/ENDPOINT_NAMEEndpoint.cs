
using FastEndpoints;
using GiraffeMetric.Server.Data.World;

namespace GiraffeMetric.Server.Features.Endpoints.ENDPOINT_FINAL_NAMESPACE;
public class ENDPOINT_NAMEEndpoint(ApplicationDbContext _applicationDbContext) : Endpoint<ENDPOINT_NAMERequest, ENDPOINT_NAMEResult>
{
    public override void Configure()
    {
        Get("ENDPOINT_URI");
        AllowAnonymous();
    }

    public override async Task HandleAsync(ENDPOINT_NAMERequest req, CancellationToken ct)
    {
        await Send.OkAsync(new()
        {
           
        });
    }
}