namespace Event.Application.DTOs
{
    public class EventDto
    {
        public string Name { get; set; }
        public List<TicketDto> Tickets { get; set; }
    }

    public class TicketDto
    {
        public string TicketNo { get; set; }
        public decimal Price { get; set; }
    }
}