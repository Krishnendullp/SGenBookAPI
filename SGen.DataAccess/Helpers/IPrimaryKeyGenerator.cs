using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGen.DataAccess.Helpers
{
    public interface IPrimaryKeyGenerator
    {
        public Task<int> GenerateNextPk<T>(Guid tenantId, Guid companyId) where T : class;
    }
}
