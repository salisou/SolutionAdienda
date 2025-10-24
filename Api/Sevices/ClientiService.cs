using Api.Data;
using Api.Models;
using Api.Sevices;
using Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace Api.Services
{
    public class ClientiService : IClientiService
    {
        private readonly ApplicationDbContext _context;

        public ClientiService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Clienti>> GetAllAsync()
        {
            return await _context.Cliente
                .OrderByDescending(c => c.Id)
                .ToListAsync();
        }

        public async Task<Clienti?> GetByIdAsync(int id)
        {
            return await _context.Cliente.FindAsync(id);
        }

        public async Task<(bool Success, ValidationProblemDetails? Validation, Clienti? Cliente)> CreateAsync(ClienteDto dto)
        {
            // verifica duplicato email
            Clienti? existente = await _context.Cliente.FirstOrDefaultAsync(c => c.Email == dto.Email);
            if (existente != null)
            {
                var modelState = new ModelStateDictionary();
                modelState.AddModelError("Email", "L'indirizzo email è già utilizzato");
                var validation = new ValidationProblemDetails(modelState);
                return (false, validation, null);
            }

            Clienti cliente = new()
            {
                Nome = dto.Nome,
                Cognome = dto.Cognome,
                Email = dto.Email,
                Telefono = dto.Telefono ?? "",
                Indirizzo = dto.Indirizzo ?? "",
                Stato = dto.Stato ?? "",
                CreatedAt = DateTime.Now
            };

            _context.Cliente.Add(cliente);
            await _context.SaveChangesAsync();

            return (true, null, cliente);
        }

        public async Task<(bool Success, ValidationProblemDetails? Validation, Clienti? Cliente)> UpdateAsync(int id, ClienteDto dto)
        {
            // controllo se esiste altro cliente con stessa email
            var altreCliente = await _context.Cliente.FirstOrDefaultAsync(c => c.Id != id && c.Email == dto.Email);
            if (altreCliente != null)
            {
                var modelState = new ModelStateDictionary();
                modelState.AddModelError("Email", "L'indirizzo email è già utilizzato da un altro cliente");
                var validation = new ValidationProblemDetails(modelState);
                return (false, validation, null);
            }

            Clienti? cliente = await _context.Cliente.FindAsync(id);
            if (cliente == null) return (false, null, null);

            cliente.Nome = dto.Nome;
            cliente.Cognome = dto.Cognome;
            cliente.Email = dto.Email;
            cliente.Telefono = dto.Telefono ?? "";
            cliente.Indirizzo = dto.Indirizzo ?? "";
            cliente.Stato = dto.Stato ?? "";

            await _context.SaveChangesAsync();

            return (true, null, cliente);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Clienti? cliente = await _context.Cliente.FindAsync(id);
            if (cliente == null) return false;
            _context.Cliente.Remove(cliente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

