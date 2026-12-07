using System;
using System.Collections.Generic;
using System.Text;

namespace DDDLesson.HR.Domain.Abstraction
{
    public abstract class Entity
    {
        public Guid Id { get; init; }
        private readonly List<IDomainEvent> _domainEvents = new List<IDomainEvent>();


        public Entity() 
            : this(Guid.Empty)
        {

        }
        public Entity(Guid id)
        {
            //Id = id;
        }


        public IReadOnlyCollection<IDomainEvent> GetDomainEvents() => _domainEvents.AsReadOnly();

        public void ClearDomainEvents() => _domainEvents.Clear();


        protected void RaiseDomainEvents(IDomainEvent domainEvent)
        {

            if (domainEvent is null) throw new ArgumentNullException(nameof(domainEvent));
            _domainEvents.Add(domainEvent);
        }
    }
}
