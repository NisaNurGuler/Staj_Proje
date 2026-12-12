using AutoMapper;
using IstikbalOdaTasarimAsistani.Controllers;
using IstikbalOdaTasarimAsistani.Models.Entities;

namespace IstikbalOdaTasarimAsistani.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<RegisterRequest, User>()
                .ForMember(dest => dest.SifreHash, opt => opt.Ignore());
        }
    }
}
