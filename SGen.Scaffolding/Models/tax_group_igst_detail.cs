using System;
using System.Collections.Generic;

namespace SGen.Scaffolding.Models;

public partial class tax_group_igst_detail
{
    public Guid tenant_id { get; set; }

    public Guid company_id { get; set; }

    public int id { get; set; }

    public int tax_group_id { get; set; }

    public int? tax_id { get; set; }

    public int? serial_no { get; set; }

    public bool? is_active { get; set; }

    public string created_by { get; set; } = null!;

    public DateTime created_on { get; set; }

    public string? updated_by { get; set; }

    public DateTime? updated_on { get; set; }

    public virtual tax? tax { get; set; }

    public virtual tax_group tax_group { get; set; } = null!;
}
