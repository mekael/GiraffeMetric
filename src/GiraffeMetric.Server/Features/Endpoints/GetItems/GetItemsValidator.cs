using FastEndpoints;
using FluentValidation;

namespace GiraffeMetric.Server.Features.Endpoints.GetItems;
public class GetItemsRequestValidator : Validator<GetItemsRequest>
{
    public GetItemsRequestValidator()
    {
        RuleFor(r=>r.AccountId).NotEmpty();
        RuleFor(r=> r.nonce).GreaterThan(0);
    }
}