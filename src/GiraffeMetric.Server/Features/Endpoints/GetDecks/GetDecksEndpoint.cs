
using FastEndpoints;
using GiraffeMetric.Server.Data.World;
using Microsoft.AspNetCore.Identity;
using GiraffeMetric.Server.Features.Shared;
using GiraffeMetric.Server.Data.World;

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


        // get all the decks, include the associated inventory items. 
        
        //TODO: figure out how we want to provide the user login rewards. 
        await Send.OkAsync( new GetDecksResult()
        {
                success = true,
                  decks = new List<GetDecksResultDeck>()
                  {
                      new GetDecksResultDeck()
                      {
                            deckId =  Random.Shared.GetHexString(24),
                             character = "/Keystone/CardSet/Revenant/Character/RevenantHavocBag",
                              deckName ="/Keystone/Language/DeckInfo/DECK_REVENANT_STARTER_NAME",
                               deckType ="DECK_STARTER",
                                demoCards = [],
                                 locked =false,
                                 // this most likely is a list of ids rather than the card names.
                                 // unsure though. 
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
