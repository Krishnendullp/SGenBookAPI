using Microsoft.EntityFrameworkCore;
using SGen.DataAccess.Contexts;
using SGen.DataAccess.Interfaces;
using SGen.Models.DTOs;
using SGen.Models.Entities;
using System;


namespace SGen.DataAccess.Repositories
{
    public class ProjectMasterRepository : IProjectMasterRepository
    {
        private readonly SGenDbContext _context;
        public ProjectMasterRepository(SGenDbContext context)
        {
            this._context = context;
        }

        public async Task<ProjectMaster> AddProjectMasterAsync(ProjectMasterDto objModel)
        {
            ProjectMaster obj = new();
            try
            {
                // Generate next ProjectId
                var getId = _context.ProjectMasters
                    .Count(x => x.TenantId == objModel.TenantId
                             && x.CompanyId == objModel.CompanyId
                             && x.IsActive == true);

                var projectId = getId + 1;

                // Master (ProjectMaster)
               obj = new ProjectMaster
                {
                    TenantId = objModel.TenantId,
                    CompanyId = objModel.CompanyId,
                    ProjectId = projectId,
                    LoaNo = objModel.LoaNo,
                    Name = objModel.Name,
                    Amount = objModel.Amount ?? 0,  // default 0 if null
                    Description = objModel.Description,
                    IsActive = objModel.IsActive ?? true,
                    CreatedBy = objModel.CreatedBy ?? "admin",
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = objModel.UpdatedBy,
                    UpdatedOn = objModel.UpdatedOn
                };

                // Save to DB
                _context.ProjectMasters.Add(obj);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Handle error properly
                Console.WriteLine($"Error while saving ProjectMaster: {ex.Message}");
            }
            return obj;
        }

        public async Task<IEnumerable<ProjectMaster>> GetAllProjectMasterAsync() =>
         await _context.ProjectMasters.ToListAsync();

    }
}
