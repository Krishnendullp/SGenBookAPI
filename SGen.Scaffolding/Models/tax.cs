using System;
using System.Collections.Generic;

namespace SGen.Scaffolding.Models;

public partial class tax
{
    public Guid tenant_id { get; set; }

    public Guid company_id { get; set; }

    public int tax_id { get; set; }

    public int tax_type_id { get; set; }

    public string? name { get; set; }

    public decimal? rate { get; set; }

    public bool? is_active { get; set; }

    public string created_by { get; set; } = null!;

    public DateTime created_on { get; set; }

    public string? updated_by { get; set; }

    public DateTime? updated_on { get; set; }

    public virtual ICollection<store_transaction_tax> store_transaction_taxes { get; set; } = new List<store_transaction_tax>();

    public virtual ICollection<tax_group_igst_detail> tax_group_igst_details { get; set; } = new List<tax_group_igst_detail>();

    public virtual ICollection<tax_group_sgst_detail> tax_group_sgst_details { get; set; } = new List<tax_group_sgst_detail>();

    public virtual tax_type tax_type { get; set; } = null!;
}
