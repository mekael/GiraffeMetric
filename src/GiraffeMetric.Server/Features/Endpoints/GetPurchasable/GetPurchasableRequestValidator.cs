using FastEndpoints;
using FluentValidation;

namespace GiraffeMetric.Server.Features.Endpoints.GetPurchasable;
public class GetPurchasableRequestValidator : Validator<GetPurchasableRequest>
{
    public GetPurchasableRequestValidator()
    {
        RuleFor(r=>r.AccountId).NotEmpty();
        RuleFor(r=> r.nonce).GreaterThan(0);
    }
}