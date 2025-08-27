using backend.Models;
using backend.Helpers;
using backend.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Services
{
    public interface IPersonaService
    {
        Task<Response<List<PersonaDto>>> GetPersonasAsync();
        Task<Response<PersonaDto>> GetPersonaByIdAsync(int id);
        Task<Response<PersonaDto>> CreatePersonaAsync(PersonaCreateDto dto);
        Task<Response<PersonaDto>> UpdatePersonaAsync(int id, PersonaDto dto);
        Task<Response<bool>> DeletePersonaAsync(int id);
    }
}
