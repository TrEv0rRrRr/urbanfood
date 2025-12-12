using Cortex.Mediator.Notifications;
using urbanfood.API.Shared.Domain.Model.Events;

namespace urbanfood.API.Shared.Application.Internal.EventHandlers
{
  public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
  {

  }
}