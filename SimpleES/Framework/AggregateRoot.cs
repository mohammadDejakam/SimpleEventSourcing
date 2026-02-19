namespace SimpleES.Framework;

public abstract class AggregateRoot<T> : Entity<T>
{
    public List<DomainEvent> _uncommitedEvent = new List<DomainEvent>();
    public IReadOnlyList<DomainEvent> GetUncommitedEvent => _uncommitedEvent.AsReadOnly();
    
    public abstract void Apply(DomainEvent @event);

    public void ApplyAndPublish(DomainEvent domainEvent)
    {
        _uncommitedEvent.Add(domainEvent);
        Apply(domainEvent);
    }
}