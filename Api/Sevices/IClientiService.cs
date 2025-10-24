using Api.Models;
using Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Api.Sevices
{
    public interface IClientiService
    {
        Task<List<Clienti>> GetAllAsync();
        Task<Clienti?> GetByIdAsync(int id);
        Task<(bool Success, ValidationProblemDetails? Validation, Clienti? Cliente)> CreateAsync(ClienteDto dto);
        Task<(bool Success, ValidationProblemDetails? Validation, Clienti? Cliente)> UpdateAsync(int id, ClienteDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
