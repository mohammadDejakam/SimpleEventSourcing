using SimpleES.Framework;

namespace SimpleES.Application.Events;

public class User : AggregateRoot<long>
{
    public long Id { get; set; }
    public string UserName { get;private set; }
    public string FirstName { get;private set; }
    public string LastName { get;private set; }
    public bool IsEmailConfirmed { get; set; }
    public bool IsActive { get;private set; }
    public override void Apply(DomainEvent @event)
    {
        When((dynamic)@event);
    }

    public void Activate()
    {
        if (!IsEmailConfirmed)
            throw new Exception("user is invalid");
        
        ApplyAndPublish(new UserActivated());
    }

    public void When(UserRegistered @event)
    {
        this.Id = @event.Id;
        this.FirstName = @event.FirstName;
        this.LastName = @event.LastName;
        this.UserName = @event.UserName;
        this.IsActive = false;
    }
    public void When(UserActivated @event)
    {
        this.IsActive = true;
    }
}