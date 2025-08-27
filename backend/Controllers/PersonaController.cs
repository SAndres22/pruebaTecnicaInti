using Microsoft.AspNetCore.Mvc;
using backend.Services;
using backend.Helpers;
using backend.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/personas")]
    public class PersonaController : ControllerBase
    {
        private readonly IPersonaService _personaService;

        public PersonaController(IPersonaService personaService)
        {
            _personaService = personaService;
        }

        // Listar todas
        [HttpGet]
        public async Task<ActionResult<Response<List<PersonaDto>>>> GetPersonas()
        {
            var response = await _personaService.GetPersonasAsync();
            return Ok(response);
        }

        // Buscar por Id
        [HttpGet("{id}")]
        public async Task<ActionResult<Response<PersonaDto>>> GetPersonaById(int id)
        {
            var response = await _personaService.GetPersonaByIdAsync(id);
            if (!response.Success) return NotFound(response);
            return Ok(response);
        }

        // Crear
        [HttpPost]
        public async Task<ActionResult<Response<PersonaDto>>> CreatePersona([FromBody] PersonaCreateDto dto)
        {
            var response = await _personaService.CreatePersonaAsync(dto);
            return CreatedAtAction(nameof(GetPersonaById), new { id = response.Data.Id }, response);
        }

        // Editar
        [HttpPut("{id}")]
        public async Task<ActionResult<Response<PersonaDto>>> UpdatePersona(int id, [FromBody] PersonaDto dto)
        {
            var response = await _personaService.UpdatePersonaAsync(id, dto);
            if (!response.Success) return NotFound(response);
            return Ok(response);
        }

        // Eliminar
        [HttpDelete("{id}")]
        public async Task<ActionResult<Response<bool>>> DeletePersona(int id)
        {
            var response = await _personaService.DeletePersonaAsync(id);
            if (!response.Success) return NotFound(response);
            return Ok(response);
        }
    }
}
