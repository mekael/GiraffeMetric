using FastEndpoints;
using FluentValidation;

namespace GiraffeMetric.Server.Features.Endpoints.FindSessions;
public class FindSessionsRequestValidator : Validator<FindSessionsRequest>
{
    public FindSessionsRequestValidator()
    {
    }
}