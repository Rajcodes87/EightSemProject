using AutoMapper;
using Pawchums.Models;
using Pawchums.DTOs;

namespace Pawchums.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Requestrescue, RequestRescueDto>().ReverseMap();
        }
    }
}