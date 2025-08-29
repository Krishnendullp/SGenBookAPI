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
    public class ItemProfile : Profile
    {
        public ItemProfile() 
        {
            CreateMap<ItemMaster, ItemMasterDto>().ReverseMap();
            CreateMap<ItemUnitMapping, ItemUnitMappingDto>().ReverseMap();
            CreateMap<Unit, UnitDto>().ReverseMap();
            CreateMap<TaxGroup, TaxGroupDto>().ReverseMap();
            CreateMap<TaxGroupIgstDetail, TaxGroupIgstDetailDto>().ReverseMap();
            CreateMap<TaxGroupSgstDetail, TaxGroupSgstDetailDto>().ReverseMap();
            CreateMap<Tax, TaxDto>().ReverseMap();  
        }
    }
}
