
using FastEndpoints;
using GiraffeMetric.Server.Data.World;
using Microsoft.AspNetCore.Identity;
using GiraffeMetric.Server.Features.Shared;
using GiraffeMetric.Server.Data.World;

namespace GiraffeMetric.Server.Features.Endpoints.LoginRewards;

public class LoginRewardsEndpoint(ApplicationDbContext _applicationDbContext,  GiraffeMetricServerState giraffeMetricServerState) : Endpoint<LoginRewardsRequest, LoginRewardsResult>
{
     public override void Configure()
    {
        Get("api/keystoneLoginRewards.php");
        AllowAnonymous();
    }

    public override async Task HandleAsync(LoginRewardsRequest req, CancellationToken ct)
    {
        
        this.Logger.LogInformation("sdkjchasdkfjhskjsdhf");
        //TODO: figure out how we want to provide the user login rewards. 
        await Send.OkAsync( new LoginRewardsResult()
        {
                success = true
                
        });
    }
 

}
