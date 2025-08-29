using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGen.DataAccess.Interfaces
{
    public interface IProjectMasterRepository
    {
      public Task<IEnumerable<ProjectMaster>> GetAllProjectMasterAsync();
      public Task<ProjectMaster> AddProjectMasterAsync(ProjectMasterDto objModel);
    }
}
