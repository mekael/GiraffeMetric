using FastEndpoints;
using FluentValidation;

namespace GiraffeMetric.Server.Features.Endpoints.GetDecks;
public class GetDecksRequestValidator : Validator<GetDecksRequest>
{
    public GetDecksRequestValidator()
    {
        RuleFor(r=>r.AccountId).NotEmpty();
        RuleFor(r=> r.nonce).GreaterThan(0);
    }
}