
using FastEndpoints;
using GiraffeMetric.Server.Data.World;
using Microsoft.AspNetCore.Identity;
using GiraffeMetric.Server.Features.Shared;
using GiraffeMetric.Server.Data.World;

namespace GiraffeMetric.Server.Features.Endpoints.Login;

public class UploadStatsEndpoint(ApplicationDbContext _applicationDbContext) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Post("stats/upload.php");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
       this.Logger.LogInformation( Utils.GetRequestObjectAsString(this.HttpContext));


        await Send.OkAsync(new()
        {


        });
    }



}
