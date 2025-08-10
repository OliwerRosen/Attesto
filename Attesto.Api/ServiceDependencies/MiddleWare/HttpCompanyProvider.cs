using Attesto.Infrastructure.Database;
using Microsoft.AspNetCore.Http;

namespace Attesto.Api.ServiceDependencies.MiddleWare;
public sealed class HttpCompanyProvider : ICurrentCompanyProvider
{
    private readonly IHttpContextAccessor _http;
    public HttpCompanyProvider(IHttpContextAccessor http) => _http = http;

    public Guid? CompanyId
        => Guid.TryParse(_http.HttpContext?.User.FindFirst("cid")?.Value, out var cid) ? cid : null;

    public bool IsPlatformAdmin
        => _http.HttpContext?.User.HasClaim("plat", "admin") == true;

}
