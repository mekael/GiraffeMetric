using FastEndpoints;
using FluentValidation;

namespace GiraffeMetric.Server.Features.Endpoints.Login;
public class AELoginRequestValidator : Validator<AELoginRequest>
{
    public AELoginRequestValidator()
    {
        RuleFor(r=> r.Date).GreaterThan(0);
        RuleFor(r=> r.Email).NotEmpty().EmailAddress();
        RuleFor(r=>r.Language).NotEmpty();
        RuleFor(r=> r.Language).NotEmpty();
        RuleFor(r=> r.Password).NotEmpty();
    }
}