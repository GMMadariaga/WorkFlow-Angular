using MediatR;

namespace WorkFlow.Domain.Common;

/// <summary>
/// Marker interface for domain events.
/// Extends INotification so MediatR can dispatch them.
/// </summary>
public interface IDomainEvent : INotification { }
