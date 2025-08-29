using AutoMapper;
using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGen.Web.Infrastructure.Mapper.MappingProfiles
{
    public class SupplierProfile : Profile
    {
        public SupplierProfile() 
        {
            CreateMap<SupplierMaster, SupplierMasterDto>().ReverseMap();
        }
    }
}
