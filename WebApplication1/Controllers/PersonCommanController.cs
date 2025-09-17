using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Shared.Messages;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonCommanController : ControllerBase
    {
        private readonly IBus _bus;
        public PersonCommanController(IBus bus)
        {
            _bus = bus;
        }
        // GET: api/PersonComman
        [HttpGet]
        public IActionResult Get()
        {
            // Example: return a simple list of persons
            var persons = new[]
            {
                new { Id = 1, Name = "Alice" },
                new { Id = 2, Name = "Bob" }
            };
            return Ok(persons);
        }

        // GET: api/PersonComman/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            // Example: return a single person by id
            var person = new { Id = id, Name = $"Person{id}" };
            return Ok(person);
        }

        // POST: api/PersonComman
        [HttpPost]
        public IActionResult Post([FromBody] Person person)
        {
            PublishToQueue(person);
            // Example: accept a new person
            return CreatedAtAction(nameof(Get), new { id = 123 }, person);
        }
        private void PublishToQueue(Person person)
        {
            _bus.Publish<IPersonMessage>(new PersonMessage
            {
                Id = person.Id,
                Name = person.Name
            });
            Console.WriteLine($" [x] Sent '{person.Name}'");
        }
    }
}