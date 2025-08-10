namespace Attesto.Domain.Aggregates.CompanyAggregate.Enums;
public enum InvitationStatus : byte
{
    Pending = 0,
    Accepted = 1,
    Revoked = 2,
    Expired = 3
}
