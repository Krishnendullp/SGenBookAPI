using SGen.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SGen.Models.DTOs
{
    public class UnitDto
    {
        public Guid TenantId { get; set; }

        public Guid CompanyId { get; set; }

        public int UnitId { get; set; }

        public int? UnitMappingId { get; set; }

        public string? UnitName { get; set; }

        public string? Description { get; set; }

        public decimal? ConversionValue { get; set; }

        public bool? IsActive { get; set; }

        public string CreatedBy { get; set; } = null!;

        public DateTime CreatedOn { get; set; }

        public string? UpdatedBy { get; set; }

        public DateTime? UpdatedOn { get; set; }

        [JsonIgnore]
        public virtual ICollection<ItemUnitMappingDto> ItemUnitMappings { get; set; } = new List<ItemUnitMappingDto>();
    }
}
