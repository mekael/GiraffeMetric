using FastEndpoints;
using FluentValidation;

namespace GiraffeMetric.Server.Features.Endpoints.GetNews;
public class GetNewsRequestValidator : Validator<GetNewsRequest>
{
    public GetNewsRequestValidator()
    {
    }
}