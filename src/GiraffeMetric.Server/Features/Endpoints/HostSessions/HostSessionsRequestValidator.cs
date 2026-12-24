using FastEndpoints;
using FluentValidation;

namespace GiraffeMetric.Server.Features.Endpoints.HostSessions;
public class HostSessionsRequestValidator : Validator<HostSessionsRequest>
{
    public HostSessionsRequestValidator()
    {
    }
}