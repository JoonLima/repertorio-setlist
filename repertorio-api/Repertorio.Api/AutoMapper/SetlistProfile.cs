using AutoMapper;
using Repertorio.Api.Domain.Entities;
using Repertorio.Api.DTOs.SetList;

namespace Repertorio.Api.AutoMapper;

public class SetlistProfile : Profile
{
  public SetlistProfile()
  {
    CreateMap<Setlist, SetlistResponseDTO>();

    CreateMap<Setlist, SetlistResumoResponseDTO>()
      .ForMember(
        dest => dest.TotalMusicas,
        opt => opt.MapFrom(src => src.Musicas == null ? 0 : src.Musicas.Count))
      .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
      .ForMember(dest => dest.Nome, opt => opt.MapFrom(src => src.Nome))
      .ForMember(dest => dest.Ativo, opt => opt.MapFrom(src => src.Ativo));

    CreateMap<SetlistMusica, SetlistMusicaResponseDTO>()
      .ForMember(dest => dest.MusicaId, opt => opt.MapFrom(src => src.MusicaId))
      .ForMember(dest => dest.Nome, opt => opt.MapFrom(src => src.Musica.Nome))
      .ForMember(dest => dest.Ordem, opt => opt.MapFrom(src => src.Ordem));
  }
}
