using AutoMapper;
using ClubesAPI.Models;
using ClubesAPI.Dtos;

namespace ClubesAPI.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Clubes
            CreateMap<Club, ClubDto>();
            CreateMap<CreateClubDto, Club>();
            CreateMap<UpdateClubDto, Club>();

            // Dirigentes
            CreateMap<Dirigente, DirigenteDto>();
            CreateMap<CreateDirigenteDto, Dirigente>();
            CreateMap<UpdateDirigenteDto, Dirigente>();

            // Socios
            CreateMap<Socio, SocioDto>();
            CreateMap<CreateSocioDto, Socio>();
            CreateMap<UpdateSocioDto, Socio>();
        }

    }
}
