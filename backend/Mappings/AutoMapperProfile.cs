using AutoMapper;
using backend.Models;
using backend.DTOs;

namespace backend.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Persona, PersonaDto>().ReverseMap();

            CreateMap<PersonaCreateDto, Persona>();
        }
    }
}
