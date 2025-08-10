namespace Attesto.Api.ServiceDependencies.MiddleWare;
public interface ICompanyLookup { Task<Guid?> ResolveIdBySlugAsync(string slug, CancellationToken ct); }

