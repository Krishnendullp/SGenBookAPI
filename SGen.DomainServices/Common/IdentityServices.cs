using Microsoft.AspNetCore.Http;
using SGen.Models.Common;
using System;
using System.Security.Claims;


namespace SGen.DomainServices.Common
{
    public class IdentityServices
    {
        public IdentityModel Identity { get; }

        public IdentityServices(IHttpContextAccessor httpContextAccessor)
        {
            var user = httpContextAccessor.HttpContext?.User;

            Identity = new IdentityModel
            {
                TenantId = Guid.Parse(user?.FindFirst("tenantId")?.Value ?? Guid.Empty.ToString()),
                CompanyId = Guid.Parse(user?.FindFirst("companyId")?.Value ?? Guid.Empty.ToString()),
                UserId = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            };
        }

    }
}
