namespace SimpleES.Framework;

public abstract class Entity<T>
{
    public T Id { get;private set; }
    
    //TODO : Implement Equality and hashcode
}