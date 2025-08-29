using System;
using System.Collections.Generic;

namespace SGen.Scaffolding.Models;

public partial class store_transaction
{
    public Guid tenant_id { get; set; }

    public Guid company_id { get; set; }

    public int store_id { get; set; }

    public int po_id { get; set; }

    public int item_id { get; set; }

    public int tax_group_id { get; set; }

    public string? transaction_type { get; set; }

    public DateTime? transaction_date { get; set; }

    public int? qty { get; set; }

    public decimal? price { get; set; }

    public decimal? total { get; set; }

    public string? remarks { get; set; }

    public bool? is_active { get; set; }

    public string created_by { get; set; } = null!;

    public DateTime created_on { get; set; }

    public string? updated_by { get; set; }

    public DateTime? updated_on { get; set; }

    public virtual item_master item_master { get; set; } = null!;

    public virtual purchase_order purchase_order { get; set; } = null!;

    public virtual ICollection<store_transaction_tax> store_transaction_taxes { get; set; } = new List<store_transaction_tax>();

    public virtual tax_group tax_group { get; set; } = null!;
}
