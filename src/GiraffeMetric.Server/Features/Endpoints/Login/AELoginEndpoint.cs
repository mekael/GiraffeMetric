
using FastEndpoints;
using GiraffeMetric.Server.Data.World;
using Microsoft.AspNetCore.Identity;
using GiraffeMetric.Server.Features.Shared;
using GiraffeMetric.Server.Data.World;

namespace GiraffeMetric.Server.Features.Endpoints.Login;

public class AELoginEndpoint(ApplicationDbContext _applicationDbContext,
            SignInManager<ApplicationUser> _signInManager, UserManager<ApplicationUser> _userManager,
             IUserStore<ApplicationUser> _userStore, GiraffeMetricServerState giraffeMetricServerState) : EndpointWithoutRequest
{
    IUserEmailStore<ApplicationUser> _emailStore = (IUserEmailStore<ApplicationUser>)_userStore;
    public override void Configure()
    {
        Post("api/login.php");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        AELoginRequest req = Utils.GetRequestObject<AELoginRequest>(this.HttpContext);
        string upperPassword = req.Password.ToUpper();

        var user = await _userManager.FindByEmailAsync(req.Email);
        if (user == null)
        {

            this.Logger.LogInformation("AELoginEndpoint => email {email} =>  User not found ", req.Email);
            this.Logger.LogWarning("AELoginEndpoint => email {email} =>  Creating new user instance ", req.Email);
            user = Activator.CreateInstance<ApplicationUser>();
            user.EmailConfirmed = true;
            user.Mongoid = Random.Shared.GetHexString(24);
            user.LastLoginTimestamp = DateTime.Now;
            await _userStore.SetUserNameAsync(user, req.Email, CancellationToken.None);
            await _emailStore.SetEmailAsync(user, req.Email, CancellationToken.None);
            await _userManager.CreateAsync(user, upperPassword);
        }



        this.Logger.LogInformation("AELoginEndpoint => email {email} =>  User Found", req.Email);

        this.Logger.LogInformation("AELoginEndpoint => email {email} =>  Signing in", req.Email);

        var result = await _signInManager.CheckPasswordSignInAsync(user, upperPassword, false);

        if (!result.Succeeded)
        {
            this.Logger.LogWarning("AELoginEndpoint => email {email} =>  Invalid credentials ", req.Email);
            await Send.ErrorsAsync(statusCode: 403);
            return;
        }

        this.Logger.LogInformation("AELoginEndpoint => email {email} =>  Successfully signed in", req.Email);

        Random rnd = new Random();

        long newNonce = rnd.NextInt64(0, long.MaxValue);
        DateTimeOffset loginTimestamp = DateTimeOffset.Now;


        user.TotalNumberOfDaysLoginCount += user.LastLoginTimestamp.Date < DateTime.Today ? 1 : 0;
        user.LoginStreak = DetermineLoginStreak(user.LastLoginTimestamp, user.LoginStreak);
        user.LastLoginTimestamp = loginTimestamp;


        this.Logger.LogInformation("AELoginEndpoint => email {email} =>  Updating user login", req.Email);
        string ipAddress = this.HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString(); ;

        LoginTrackingItem loginTrackingItem = new LoginTrackingItem()
        {
            ApplicationUserId = user.Id,
            Nonce = newNonce,
            IPAddress = ipAddress,
            LoginTimestamp = user.LastLoginTimestamp
        };
        _applicationDbContext.LoginTrackingItems.Add(loginTrackingItem);

        IdentityResult identityResult = null;
        try
        {
            this.Logger.LogInformation("AELoginEndpoint => email {email} =>  Updating user login", req.Email);
            identityResult = await _userManager.UpdateAsync(user);
            _applicationDbContext.SaveChanges();
            this.Logger.LogInformation("AELoginEndpoint => email {email} =>  User updated", req.Email);
        }
        catch (Exception ex)
        {
            this.Logger.LogError("AELoginEndpoint => email {email} =>  Exception while updating user login {Ex}", req.Email, ex);
            await Send.ErrorsAsync(statusCode: 500);
            return;
        }

        giraffeMetricServerState.AddLoggedInUser(user.Id, user.Mongoid, newNonce, ipAddress);


        //TODO: store IRC and NRS ip addresses in config so we can pass them in the auth response. 
        await Send.OkAsync(new AELoginResult()
        {
            BuildLabel = "",
            Id = user.Mongoid,
            nonce = newNonce,
            DisplayName = user.Email,
        });
    }

    private int DetermineLoginStreak(DateTimeOffset lastLoginTimestamp, int currentStreak)
    {
        if (lastLoginTimestamp.Date == DateTime.Today)
        {
            //we'ven already  incremented
        }
        else if (lastLoginTimestamp.Date == DateTime.Today.AddDays(-1))
        {
            currentStreak += 1;
        }
        else
        {
            currentStreak = 0;
        }
        return currentStreak;
    }


}
