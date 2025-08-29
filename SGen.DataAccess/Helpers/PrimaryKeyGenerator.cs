using Microsoft.EntityFrameworkCore;
using SGen.DataAccess.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGen.DataAccess.Helpers
{
    public class PrimaryKeyGenerator : IPrimaryKeyGenerator
    {
        private readonly SGenDbContext _dbContext;

        public PrimaryKeyGenerator(SGenDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> GenerateNextPk<T>(Guid tenantId, Guid companyId) where T : class
        {
            var entityType = _dbContext.Model.FindEntityType(typeof(T))
                ?? throw new InvalidOperationException($"Entity type '{typeof(T).Name}' not found in DbContext.");

            var keyProperties = entityType.FindPrimaryKey()?.Properties
                ?? throw new InvalidOperationException($"Entity type '{typeof(T).Name}' does not have a primary key.");

            if (keyProperties.Count != 3)
                throw new InvalidOperationException("Expected composite key with TenantId, CompanyId and a numeric PK.");

            var pkProperty = keyProperties.FirstOrDefault(p => p.ClrType == typeof(int));
            if (pkProperty == null)
                throw new InvalidOperationException("No int PK found in composite key.");

            var pkName = pkProperty.Name;

            var lastId = await _dbContext.Set<T>()
                .Where(x => EF.Property<Guid>(x, "TenantId") == tenantId &&
                            EF.Property<Guid>(x, "CompanyId") == companyId)
                .Select(x => EF.Property<int>(x, pkName))
                .OrderByDescending(id => id)
                .FirstOrDefaultAsync();

            return lastId <= 0 ? 1 : lastId + 1;
        }
    }
}
