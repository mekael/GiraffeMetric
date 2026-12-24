using FastEndpoints;
using FluentValidation;

namespace GiraffeMetric.Server.Features.Endpoints.GetProfileInfo;
public class GetProfileInfoRequestValidator : Validator<GetProfileInfoRequest>
{
    public GetProfileInfoRequestValidator()
    {
    }
}