using System.Reflection.Metadata.Ecma335;
using System.Security.AccessControl;
using SimpleES.Framework;

namespace SimpleES.Application.Events;

public class UserRegistered : DomainEvent
{
    public long Id { get; set; }
    public string UserName { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

}
public class UserActivated : DomainEvent
{
    public long UserId { get; set; }
}