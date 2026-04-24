using Event.Application.DTOs;

namespace Event.Application.Interfaces
{
    public interface IEventService
    {
        Task AddEvent(EventDto dto);
    }
}