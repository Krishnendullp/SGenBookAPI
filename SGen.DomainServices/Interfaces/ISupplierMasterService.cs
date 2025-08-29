using SGen.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGen.DomainServices.Interfaces
{
    public interface ISupplierMasterService
    {
        public Task<IEnumerable<SupplierMasterDto>> GetAllSupplierMasterAsync();
        public Task<SupplierMasterDto> AddSupplierMasterAsync(SupplierMasterDto objModel);
    }
}
