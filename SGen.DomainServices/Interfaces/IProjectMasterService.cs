using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;

namespace SGen.DomainServices.Interfaces
{
    public interface IProjectMasterService
    {
       public Task<IEnumerable<ProjectMasterDto>> GetAllProjectMasterAsync();
       public Task<ProjectMasterDto> AddProjectMasterAsync(ProjectMasterDto objModel);
    }
}
