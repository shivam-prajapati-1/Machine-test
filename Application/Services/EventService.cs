using Event.Domain;
using Event.Infrastructure.Data;
using Event.Application.DTOs;
using Event.Application.Interfaces;

namespace Event.Application.Services
{
    public class EventService : IEventService
    {
        private readonly AppDbContext _context;

        public EventService(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddEvent(EventDto dto)
        {
            var ev = new Event.Domain.Event
            {
                Name = dto.Name,
                Tickets = dto.Tickets.Select(t => new Ticket
                {
                    TicketNo = t.TicketNo,
                    Price = t.Price
                }).ToList()
            };

            _context.Events.Add(ev);
            await _context.SaveChangesAsync();
        }
    }
}