using Navillus.ConstructionManagement.Platform.u202422816.Shared.Domain.Model.Events;
using Cortex.Mediator.Notifications;

namespace Navillus.ConstructionManagement.Platform.u202422816.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
}