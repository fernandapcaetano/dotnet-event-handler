namespace EventHandler.Interfaces
{
    public interface IDomainEvent {}

    public interface IEventHandler<in TEvent>
    where TEvent : IDomainEvent
    {
        Task HandleAsync(TEvent @event, CancellationToken ct);
    }


}
