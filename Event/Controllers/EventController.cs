using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Event.Application.DTOs;
using Event.Application.Interfaces;

public class EventController : Controller
{
    private readonly IEventService _service;

    public EventController(IEventService service)
    {
        _service = service;
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> SaveEvent(string name, string ticketsJson)
    {
        var tickets = JsonConvert.DeserializeObject<List<TicketDto>>(ticketsJson);

        var dto = new EventDto
        {
            Name = name,
            Tickets = tickets
        };

        await _service.AddEvent(dto);

        return RedirectToAction("Create");
    }
}