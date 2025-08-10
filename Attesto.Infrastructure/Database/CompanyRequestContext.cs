namespace Attesto.Infrastructure.Database;
public sealed class CompanyRequestContext
{
    public Guid? CompanyId { get; set; }
    public bool IsPlatformAdmin { get; set; }
}
