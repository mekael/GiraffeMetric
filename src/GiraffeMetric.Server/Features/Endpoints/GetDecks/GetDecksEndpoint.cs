
using FastEndpoints;
using GiraffeMetric.Server.Data;
using Microsoft.AspNetCore.Identity;
using GiraffeMetric.Server.Features.Shared;
using GiraffeMetric.Server.Data;

namespace GiraffeMetric.Server.Features.Endpoints.GetDecks;

public class GetDecksEndpoint(ApplicationDbContext _applicationDbContext,  GiraffeMetricServerState giraffeMetricServerState) : Endpoint<GetDecksRequest, GetDecksResult>
{
     public override void Configure()
    {
        Get("api/keystoneGetDecks.php");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetDecksRequest req, CancellationToken ct)
    {
        
        this.Logger.LogInformation("sdkjchasdkfjhskjsdhf");
        //TODO: figure out how we want to provide the user login rewards. 
        await Send.OkAsync( new GetDecksResult()
        {
                success = true,
                  decks = new List<GetDecksResultDeck>()
                  {
                      new GetDecksResultDeck()
                      {
                            deckId =  new MongoId(Random.Shared.GetHexString(24)),
                             character = "/Keystone/CardSet/Revenant/Character/RevenantHavocBag",
                              deckName ="/Keystone/Language/DeckInfo/DECK_REVENANT_STARTER_NAME",
                               deckType ="DECK_STARTER",
                                demoCards = [],
                                 locked =0,
                           cards =["/Keystone/CardSet/Revenant/Card/DesoBuffHighPowerDentistRounds",
                                    "/Keystone/CardSet/Revenant/Card/DesoPickUpDefiler",
                                    "/Keystone/CardSet/Generic/Card/BuffRapidReload",
                                    "/Keystone/CardSet/Revenant/Card/DesoBuffShotgunRange",
                                    "/Keystone/CardSet/Revenant/Card/DesoPickUpRiptide",
                                    "/Keystone/CardSet/Revenant/Card/DesoPowerUpInstantBag",
                                    "/Keystone/CardSet/Revenant/Card/DesoBuffHighPowerDentistRounds",
                                    "/Keystone/CardSet/Revenant/Card/DesoPickUpDefiler",
                                    "/Keystone/CardSet/Generic/Card/BuffRapidReload",
                                    "/Keystone/CardSet/Revenant/Card/DesoBuffShotgunRange",
                                    "/Keystone/CardSet/Revenant/Card/DesoPickUpRiptide",
                                    "/Keystone/CardSet/Revenant/Card/DesoPowerUpInstantBag"]
                      }
                  }
                
        });
    }
 

}
