using System;
using System.Collections.Generic;

namespace SGen.Scaffolding.Models;

public partial class item_unit_mapping
{
    public Guid tenant_id { get; set; }

    public Guid company_id { get; set; }

    public int unit_mapping_id { get; set; }

    public int? unit_id { get; set; }

    public int? item_id { get; set; }

    public bool? is_default { get; set; }

    public bool? is_active { get; set; }

    public string created_by { get; set; } = null!;

    public DateTime created_on { get; set; }

    public string? updated_by { get; set; }

    public DateTime? updated_on { get; set; }

    public virtual ICollection<item_master> item_masters { get; set; } = new List<item_master>();

    public virtual unit? unit { get; set; }
}
