using System;
using System.Collections.Generic;

namespace SGen.Scaffolding.Models;

public partial class store_transaction_tax
{
    public Guid tenant_id { get; set; }

    public Guid company_id { get; set; }

    public int store_tax_id { get; set; }

    public int store_id { get; set; }

    public int tax_id { get; set; }

    public decimal? tax_percentage { get; set; }

    public decimal? tax_amount { get; set; }

    public bool is_active { get; set; }

    public string created_by { get; set; } = null!;

    public DateTime created_on { get; set; }

    public string? updated_by { get; set; }

    public DateTime? updated_on { get; set; }

    public virtual store_transaction store_transaction { get; set; } = null!;

    public virtual tax tax { get; set; } = null!;
}
