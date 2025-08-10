using FastEndpoints;
using FluentValidation.Results;
using System.Security.Claims;


namespace Attesto.Api.ServiceDependencies.MiddleWare;
public sealed class RequireCompanyPreProcessor<TReq> : PreProcessor<TReq, object>
{
    public override Task PreProcessAsync(IPreProcessorContext<TReq> ctx, object state, CancellationToken ct)
    {
        var user = ctx.HttpContext.User;

        var isPlat = user.HasClaim("plat", "admin");
        var hasCid = Guid.TryParse(user.FindFirstValue("cid"), out _);

        if (!isPlat && !hasCid)
        {
            // 400 via validation
            ctx.ValidationFailures.Add(new ValidationFailure("company", "No company selected."));
        }

        return Task.CompletedTask;
    }
}

