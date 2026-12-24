using FastEndpoints;
using FluentValidation;

namespace GiraffeMetric.Server.Features.Endpoints.LoginRewards;
public class LoginRewardsRequestValidator : Validator<LoginRewardsRequest>
{
    public LoginRewardsRequestValidator()
    {
        RuleFor(r=>r.AccountId).NotEmpty();
        RuleFor(r=> r.nonce).GreaterThan(0);
    }
}