using Api.Models;
using Api.Services;
using Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientiController : ControllerBase
    {
        private readonly ClientiService _service;

        public ClientiController(ClientiService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<List<Clienti>> GetAllClienti() => await _service.GetAllAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Clienti>> GetClienteById([FromForm] int id)
        {
            Clienti? cliente = await _service.GetByIdAsync(id);
            if (cliente is null) return NotFound();
            return cliente;
        }

        [HttpPost]
        public async Task<ActionResult> CreateCliente([FromForm] ClienteDto dto)
        {
            var result = await _service.CreateAsync(dto);
            if (!result.Success)
            {
                if (result.Validation != null) return BadRequest(result.Validation);
                return BadRequest();
            }
            return Ok(result.Cliente);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCliete([FromForm] int id, [FromForm] ClienteDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            if (!result.Success)
            {
                // se Cliente null e Validation null => non trovato
                if (result.Validation != null) return BadRequest(result.Validation);
                return NotFound();
            }
            return Ok(result.Cliente);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCLiente([FromForm] int id)
        {
            bool deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return Ok();
        }
    }
}