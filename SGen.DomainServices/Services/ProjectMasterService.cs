using AutoMapper;
using SGen.DataAccess.Interfaces;
using SGen.DataAccess.Repositories;
using SGen.DomainServices.Interfaces;
using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;

namespace SGen.DomainServices.Services
{
    public class ProjectMasterService : IProjectMasterService
    {
        private readonly IGenericRepository<ProjectMaster> _repo;
        private readonly IProjectMasterRepository _repository;
        private readonly IMapper _mapper;

        public ProjectMasterService(IGenericRepository<ProjectMaster> repo, IProjectMasterRepository repository, IMapper mapper)
        {
            _repo = repo;
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ProjectMasterDto> AddProjectMasterAsync(ProjectMasterDto objModel)
        {
            var result = await _repository.AddProjectMasterAsync(objModel);
            return _mapper.Map<ProjectMasterDto>(result);
        }

        public async Task<IEnumerable<ProjectMasterDto>> GetAllProjectMasterAsync()
        {
            var result = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<ProjectMasterDto>>(result);
        }
    }
}
