using AutoMapper;
using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;


namespace SGen.Web.Infrastructure.Mapper.MappingProfiles
{
    public class ProjectProfile : Profile
    {
        public ProjectProfile()
        {
            CreateMap<ProjectMaster, ProjectMasterDto>().ReverseMap();
        }
    }
}
