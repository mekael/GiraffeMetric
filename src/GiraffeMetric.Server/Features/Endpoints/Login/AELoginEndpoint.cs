
using FastEndpoints;
using GiraffeMetric.Server.Data;
using Microsoft.AspNetCore.Identity;

namespace GiraffeMetric.Server.Features.Endpoints.Login;

public class MyEndpoint(ApplicationDbContext applicationDbContext, UserManager<ApplicationUser> _userManager) : Endpoint<AELoginRequest, AELoginResult>
{
    public override void Configure()
    {
        Post("api/login.php");
        AllowAnonymous();
    }

    public override async Task HandleAsync(AELoginRequest req, CancellationToken ct)
    {
        string upperPassword = req.Password.ToUpper();

        var user = await _userManager.FindByEmailAsync(req.Email);
        if (user == null)
        {
            // create user 
        }

        //  check the password

        //  

        this.Logger.LogInformation("");

        await Send.OkAsync(new()
        {

        });
    }
}