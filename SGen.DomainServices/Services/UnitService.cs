using AutoMapper;
using SGen.DataAccess.Interfaces;
using SGen.DomainServices.Interfaces;
using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGen.DomainServices.Services
{
    public class UnitService : IUnitService
    {
        private readonly IGenericRepository<Unit> _repository;
        private readonly IMapper _mapper;
        public UnitService(IGenericRepository<Unit> repository, IMapper mapper)
        { 
            _repository = repository;
            _mapper = mapper;
        }
        public Task<UnitDto> AddUnitAsync(UnitDto objModel)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<UnitDto>> GetAllUnitAsync()
        {
            var result = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<UnitDto>>(result);
        }
    }
}
