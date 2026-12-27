
using FastEndpoints;
using GiraffeMetric.Server.Data.World;
using GiraffeMetric.Server.Features.Shared;

namespace GiraffeMetric.Server.Features.Endpoints.HostSessions;

public class HostSessionsEndpoint(ApplicationDbContext _applicationDbContext) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Post("/api/hostSession.php");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
                this.Logger.LogInformation($"HostSessionsEndpoint \n\n\n\n {Utils.GetRequestObjectAsString(this.HttpContext)}");

/*
 {"maxPlayers":10,"minPlayers":1,"privateSlots":0,"scoreLimit":225,"timeLimit":900,"gameModeId":8388607,"eloRating":0,"regionId":1,"difficulty":0,"hasStarted":false,"enableVoice":true,"matchType":"RANKED","maps":[],"originalSessionId":"","usingPlayNow":false,"customSettings":"{\"Dedicated\":false,\"GameType\":\"/Keystone/GameRules/KeystoneModeGameRules\",\"GameId\":\"\",\"Level\":\"\",\"MapName\":\"\",\"GameState\":0,\"SQ\":[]}","teamSlots[i]":5,"teamSlots[i]":5,"teamSlots[i]":5,"teamSlots[i]":5,"rewardSeed":-1,"guildId":"","buildId":1323695,"manifestHashCRC":3971697493,"freePublic":9,"freePrivate":0,"freeTeam0":5,"freeTeam1":5,"freeTeam2":5,"freeTeam3":5}

*/

        HostSessionsRequest req = Utils.GetRequestObject<HostSessionsRequest>(this.HttpContext);
        req.AccountId = Query<string>("accountId", false);
        req.Nonce = Query<long>("nonce", false);


        await Send.OkAsync(new()
        {

        });
    }
}