using System;
using System.Collections.Generic;

namespace SGen.Models.Entities;

public partial class ItemUnitMapping
{
    public Guid TenantId { get; set; }

    public Guid CompanyId { get; set; }

    public int UnitMappingId { get; set; }

    public int? UnitId { get; set; }

    public int? ItemId { get; set; }

    public bool? IsDefault { get; set; }

    public bool? IsActive { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual ICollection<ItemMaster> ItemMasters { get; set; } = new List<ItemMaster>();

    public virtual Unit? Units { get; set; }
}
