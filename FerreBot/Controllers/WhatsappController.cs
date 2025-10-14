using FerreBot.Context;
using FerreBot.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FerreBot.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WhatsappController : ControllerBase
    {
        private readonly AppDbContext _db;

        public WhatsappController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost("receive")]
        public async Task<IActionResult> Receive([FromForm] WhatsappMessage message)
        {
            Console.WriteLine($"Mensaje recibido de {message.From}: {message.Body}");

            string reply;

            var product = await _db.Products
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(p => message.Body.ToLower().Contains(p.Name.ToLower()));

            if (product != null)
            {
                reply = product.Stock > 0
                    ? $"Tenemos {product.Name}\nPrecio: ${product.Price}\nStock: {product.Stock} unidades."
                    : $"Lo siento, {product.Name} está sin stock por ahora.";
            }
            else
            {
                reply = "Hola! Preguntame por algún producto (ej: 'Tenés martillo stanley?')";
            }

            // Twilio espera XML válido con Content-Type application/xml
            var twiml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<Response>
    <Message>{reply}</Message>
</Response>";

            return Content(twiml, "application/xml");
        }
    }
}
