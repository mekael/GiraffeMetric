using FastEndpoints;
using FluentValidation;

namespace GiraffeMetric.Server.Features.Endpoints.UploadStats;
public class UploadStatsRequestValidator : Validator<UploadStatsRequest>
{
    public UploadStatsRequestValidator()
    {
        RuleFor(r=>r.AccountId).NotEmpty();
        RuleFor(r=> r.nonce).GreaterThan(0);
    }
}