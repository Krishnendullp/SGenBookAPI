using System;
using System.Collections.Generic;

namespace SGen.Scaffolding.Models;

public partial class unit
{
    public Guid tenant_id { get; set; }

    public Guid company_id { get; set; }

    public int unit_id { get; set; }

    public int? unit_mapping_id { get; set; }

    public string? unit_name { get; set; }

    public string? description { get; set; }

    public decimal? conversion_value { get; set; }

    public bool? is_active { get; set; }

    public string created_by { get; set; } = null!;

    public DateTime created_on { get; set; }

    public string? updated_by { get; set; }

    public DateTime? updated_on { get; set; }

    public virtual ICollection<item_unit_mapping> item_unit_mappings { get; set; } = new List<item_unit_mapping>();
}
