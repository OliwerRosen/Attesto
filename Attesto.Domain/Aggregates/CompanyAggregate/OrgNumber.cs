namespace Attesto.Domain.Aggregates.CompanyAggregate;
public record class OrgNumber
{
    public OrgNumber(string value)
    {
        Value = value;
    }
    private OrgNumber() { }
    public string Value { get; internal set; }
}
