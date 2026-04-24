namespace Event.Domain
{
    public class Ticket
    {
        public int Id { get; set; }
        public string TicketNo { get; set; }
        public decimal Price { get; set; }

        public int EventId { get; set; }
    }
}