using SGen.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGen.DomainServices.Interfaces
{
    public interface IUnitService
    {
        public Task<IEnumerable<UnitDto>> GetAllUnitAsync();
        public Task<UnitDto> AddUnitAsync(UnitDto objModel);
    }
}
