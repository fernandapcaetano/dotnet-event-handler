namespace EventHandler.Interfaces
{
    public abstract class Entity
    {
        private readonly List<IDomainEvent> _events = new();
        public IReadOnlyCollection<IDomainEvent> Events => _events;

        protected void AddEvent(IDomainEvent @event)
            => _events.Add(@event);

        public void ClearEvents() => _events.Clear();
    }
}
