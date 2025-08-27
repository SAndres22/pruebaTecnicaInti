using Microsoft.EntityFrameworkCore;
using backend.Models;
using backend.Helpers;
using backend.DTOs;
using backend.Data;
using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Services
{
    public class PersonaService : IPersonaService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public PersonaService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // Listar todas
        public async Task<Response<List<PersonaDto>>> GetPersonasAsync()
        {
            var personas = await _context.Personas.ToListAsync();
            var personasDto = _mapper.Map<List<PersonaDto>>(personas);

            return new Response<List<PersonaDto>>(personasDto, true, "Listado de personas obtenido correctamente");
        }

        // Buscar por Id
        public async Task<Response<PersonaDto>> GetPersonaByIdAsync(int id)
        {
            var persona = await _context.Personas.FindAsync(id);
            if (persona == null)
                return new Response<PersonaDto>(null, false, $"No se encontró persona con Id {id}");

            var personaDto = _mapper.Map<PersonaDto>(persona);
            return new Response<PersonaDto>(personaDto, true, "Persona encontrada");
        }

        // Crear
        public async Task<Response<PersonaDto>> CreatePersonaAsync(PersonaCreateDto dto)
        {
            var persona = _mapper.Map<Persona>(dto);

            _context.Personas.Add(persona);
            await _context.SaveChangesAsync();

            var personaDto = _mapper.Map<PersonaDto>(persona);
            return new Response<PersonaDto>(personaDto, true, "Persona creada exitosamente");
        }

        // Editar
        public async Task<Response<PersonaDto>> UpdatePersonaAsync(int id, PersonaDto dto)
        {
            try
            {
                if (id != dto.Id)
                    return new Response<PersonaDto>(null, false, "El id del body no coincide con la URL");

                var personaExistente = await _context.Personas.FindAsync(id);
                if (personaExistente == null)
                    return new Response<PersonaDto>(null, false, $"No se encontró persona con Id {id}");

                personaExistente.Nombre = dto.Nombre;
                personaExistente.Apellido = dto.Apellido;
                personaExistente.DocumentoIdentidad = dto.DocumentoIdentidad;
                personaExistente.TipoDocumento = dto.TipoDocumento;
                personaExistente.Correo = dto.Correo;
                personaExistente.Telefono = dto.Telefono;

                await _context.SaveChangesAsync();

                var personaDto = _mapper.Map<PersonaDto>(personaExistente);
                return new Response<PersonaDto>(personaDto, true, "Persona actualizada exitosamente");
            }
            catch (Exception ex)
            {
                return new Response<PersonaDto>(null, false, $"Error al actualizar la persona: {ex.Message}");
            }
        }



        // Eliminar
        public async Task<Response<bool>> DeletePersonaAsync(int id)
        {
            var persona = await _context.Personas.FindAsync(id);
            if (persona == null)
                return new Response<bool>(false, false, $"No se encontró persona con Id {id}");

            _context.Personas.Remove(persona);
            await _context.SaveChangesAsync();

            return new Response<bool>(true, true, "Persona eliminada exitosamente");
        }
    }
}
