namespace SimpleES.Framework;

public abstract class DomainEvent
{
    protected DomainEvent()
    {
        EventId = Guid.NewGuid();
        PublishDataTime = DateTime.Now;
    }

    public Guid EventId { get; private set; }
    public DateTime PublishDataTime { get; private set; }
}