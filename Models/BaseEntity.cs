namespace ResponsiJunpro.Models;

public abstract class BaseEntity
{
    public abstract bool Validate();

    public virtual string GetInfo() => GetType().Name;
}

