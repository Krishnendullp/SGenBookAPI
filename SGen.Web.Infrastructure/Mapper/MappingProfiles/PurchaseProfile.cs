using AutoMapper;
using SGen.Models.Dtos;
using SGen.Models.DTOs;
using SGen.Models.Entities;


namespace SGen.Web.Infrastructure.Mapper.MappingProfiles
{
    public class PurchaseProfile : Profile
    {
        public PurchaseProfile() 
        {
            CreateMap<PurchaseOrder, PurchaseOrderDto>().ReverseMap();
            CreateMap<ProjectMaster, ProjectMasterDto>().ReverseMap();
            CreateMap<StoreTransaction, StoreTransactionDto>().ReverseMap();
            CreateMap<ItemMaster, ItemMasterDto>().ReverseMap();
            CreateMap<StoreTransactionTax, StoreTransactionTaxDto>().ReverseMap();
        }
    }
}
