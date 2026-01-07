using AutoMapper;
using Repertorio.Api.Application.DTOs.Musica;
using Repertorio.Api.Domain.Entities;

namespace Repertorio.Api.AutoMapper;

public class MusicaProfile : Profile
{
    public MusicaProfile()
    {
        CreateMap<Musica, MusicaResponseDTO>();
    }
}
