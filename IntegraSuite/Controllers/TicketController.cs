using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using IntegraSuite.Models;
using IntegraSuite.Models.CRM;
using IntegraSuite.Models.Core;
using MongoDB.Driver;

namespace IntegraSuite.Controllers
{
    [ApiController]
    [Route("Ticket")]
    [Authorize]
    public class TicketController : ControllerBase
    {
        private readonly IntegraSuiteDbContext _db;

        public TicketController(IntegraSuiteDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public List<Ticket> GetAllTickets()
        {
            var tickets = _db.Ticket.Find(x => x.isActive && !x.isDeleted).ToList();
            return tickets;
        }

        [HttpGet("{id}")]
        public Ticket GetTicketById(string id)
        {
            var ticket = _db.Ticket.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (ticket == null)
                throw new KeyNotFoundException("Ticket not found");

            return ticket;
        }

        [HttpPost]
        public Ticket CreateTicket([FromBody] Ticket ticket)
        {
            if (string.IsNullOrEmpty(ticket.Subject) || string.IsNullOrEmpty(ticket.Description))
                throw new BadHttpRequestException("Subject and Description are required");

            if (string.IsNullOrEmpty(ticket.TicketNumber))
            {
                // Generate ticket number if not provided
                var year = DateTime.Now.Year;
                var count = _db.Ticket.CountDocuments(x => x.TicketNumber.StartsWith($"TKT-{year}"));
                ticket.TicketNumber = $"TKT-{year}-{(count + 1):D3}";
            }

            // Always generate new Id, ignore any Id sent from client
            ticket.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            ticket.isActive = true;
            ticket.isDeleted = false;
            ticket.addedById = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            ticket.addedOn = DateTime.Now;

            // Set CreatedByUserId if not provided
            if (string.IsNullOrEmpty(ticket.CreatedByUserId))
                ticket.CreatedByUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            _db.Ticket.InsertOne(ticket);

            return ticket;
        }

        [HttpPut("{id}")]
        public Ticket UpdateTicket(string id, [FromBody] Ticket ticket)
        {
            var existingTicket = _db.Ticket.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (existingTicket == null)
                throw new KeyNotFoundException("Ticket not found");

            if (string.IsNullOrEmpty(ticket.Subject) || string.IsNullOrEmpty(ticket.Description))
                throw new BadHttpRequestException("Subject and Description are required");

            ticket.Id = id;
            ticket.TicketNumber = existingTicket.TicketNumber; // Preserve ticket number
            ticket.isActive = existingTicket.isActive;
            ticket.isDeleted = existingTicket.isDeleted;
            ticket.addedById = existingTicket.addedById;
            ticket.addedOn = existingTicket.addedOn;
            ticket.CreatedByUserId = existingTicket.CreatedByUserId; // Preserve creator
            ticket.modifiedById = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            ticket.modifiedOn = DateTime.Now;

            // Set ResolvedDate if status is Resolved
            if (ticket.Status == TicketStatus.Resolved && !ticket.ResolvedDate.HasValue)
            {
                ticket.ResolvedDate = DateTime.Now;
            }

            _db.Ticket.ReplaceOne(x => x.Id == id, ticket);

            return ticket;
        }

        [HttpDelete("{id}")]
        public MessageResponse DeleteTicket(string id)
        {
            var ticket = _db.Ticket.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (ticket == null)
                throw new KeyNotFoundException("Ticket not found");

            ticket.isDeleted = true;
            ticket.isActive = false;
            ticket.deletedById = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            ticket.deletedOn = DateTime.Now;

            _db.Ticket.ReplaceOne(x => x.Id == id, ticket);

            return new MessageResponse { Message = "Ticket deleted successfully" };
        }
    }
}

