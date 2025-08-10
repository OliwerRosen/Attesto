using Attesto.Domain.Seedwork;

namespace Attesto.Domain.Aggregates.Company;
public class CompanyUser : Entity
{
    public string PrimaryEmail { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset LastLoginAt { get; set; }
    public string PasswordHash { get; set; }
    public string PasswordSalt { get; set; }
    
}
