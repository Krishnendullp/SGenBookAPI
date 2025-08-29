using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGen.Models.Common
{
    public class IdentityModel
    {
        public Guid TenantId { get; set; }
        public Guid CompanyId { get; set; }
        public string UserId { get; set; }
    }
}
