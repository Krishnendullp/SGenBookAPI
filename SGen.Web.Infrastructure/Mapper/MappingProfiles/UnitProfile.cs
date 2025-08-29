using AutoMapper;
using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;


namespace SGen.Web.Infrastructure.Mapper.MappingProfiles
{
    public class UnitProfile : Profile
    {
        public UnitProfile() 
        {
            CreateMap<Unit, UnitDto>();
        }
    }
}
