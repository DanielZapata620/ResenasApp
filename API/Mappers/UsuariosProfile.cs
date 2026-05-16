using API.Models.DTOs;
using API.Models.Entities;
using AutoMapper;

namespace API.Mappers
{
    public class UsuariosProfile : Profile
    {
        public UsuariosProfile()
        {
            CreateMap<Usuario, UsuarioDTO>();
            CreateMap<RegistroUsuarioDTO, Usuario>();
        }
    }
}
