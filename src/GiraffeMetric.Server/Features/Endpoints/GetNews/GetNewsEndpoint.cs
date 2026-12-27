
using FastEndpoints;
using GiraffeMetric.Server.Data.World;

namespace GiraffeMetric.Server.Features.Endpoints.GetNews;
public class GetNewsEndpoint(ApplicationDbContext _applicationDbContext) : Endpoint<GetNewsRequest, GetNewsResult>
{
    public override void Configure()
    {
        Get("/api/keystoneGetNews.php");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetNewsRequest req, CancellationToken ct)
    {
        await Send.OkAsync(new()
        {
           
        });
    }
}