
using FastEndpoints;

namespace GiraffeMetric.Server.Features.Endpoints.ENDPOINT_FINAL_NAMESPACE;
public class ENDPOINT_NAMEEndpoint : Endpoint<ENDPOINT_NAMERequest, ENDPOINT_NAMEResult>
{
    public override void Configure()
    {
        Post("");
        AllowAnonymous();
    }

    public override async Task HandleAsync(ENDPOINT_NAMERequest req, CancellationToken ct)
    {
        await Send.OkAsync(new()
        {
           
        });
    }
}