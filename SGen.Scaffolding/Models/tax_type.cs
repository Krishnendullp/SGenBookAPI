using System;
using System.Collections.Generic;

namespace SGen.Scaffolding.Models;

public partial class tax_type
{
    public Guid tenant_id { get; set; }

    public Guid company_id { get; set; }

    public int tax_type_id { get; set; }

    public string? tax_name { get; set; }

    public decimal? tax_rate { get; set; }

    public bool? is_active { get; set; }

    public string created_by { get; set; } = null!;

    public DateTime created_on { get; set; }

    public string? updated_by { get; set; }

    public DateTime? updated_on { get; set; }

    public virtual ICollection<tax> taxes { get; set; } = new List<tax>();
}
