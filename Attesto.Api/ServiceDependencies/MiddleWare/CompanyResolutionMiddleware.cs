//using Attesto.Infrastructure.Database;
//using Microsoft.AspNetCore.Http;

//namespace Attesto.Api.ServiceDependencies.MiddleWare;
//public sealed class CompanyResolutionMiddleware
//{
//    private readonly RequestDelegate _next;
//    public CompanyResolutionMiddleware(RequestDelegate next) => _next = next;

//    public async Task Invoke(HttpContext http, CompanyRequestContext ctx, ICompanyLookup lookup /* optional */)
//    {
//        // 1) platform admin?
//        var user = http.User;
//        var isPlatformAdmin = user.HasClaim("plat", "admin"); // or map from your User.IsPlatformAdmin
//        ctx.IsPlatformAdmin = isPlatformAdmin;

//        // 2) company from claim (preferred)
//        var cidClaim = user.FindFirst("cid")?.Value;
//        if (Guid.TryParse(cidClaim, out var cid))
//            ctx.CompanyId = cid;

//        // 3) or from header (allow only for platform admin)
//        if (ctx.CompanyId is null && isPlatformAdmin &&
//            http.Request.Headers.TryGetValue("X-Company-Id", out var h) &&
//            Guid.TryParse(h.ToString(), out var headerCid))
//            ctx.CompanyId = headerCid;

//        // 4) or from route slug (e.g., /acme/invoices)
//        if (ctx.CompanyId is null && http.Request.RouteValues.TryGetValue("companySlug", out var slugObj))
//        {
//            var slug = slugObj?.ToString();
//            if (!string.IsNullOrWhiteSpace(slug))
//                ctx.CompanyId = await lookup.ResolveIdBySlugAsync(slug!, http.RequestAborted);
//        }

//        // Optional safety: if this endpoint requires a tenant and we still don't have one → 400/401
//        await _next(http);
//    }
//}
