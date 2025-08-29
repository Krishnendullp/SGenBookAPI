using System;
using System.Collections.Generic;

namespace SGen.Scaffolding.Models;

public partial class purchase_order_detail
{
    public Guid tenant_id { get; set; }

    public Guid company_id { get; set; }

    public int po_detail_id { get; set; }

    public int? po_id { get; set; }

    public int? item_id { get; set; }

    public int? tax_group_id { get; set; }

    public int? qty { get; set; }

    public decimal? rate { get; set; }

    public decimal? gross_amount { get; set; }

    public decimal? net_amount { get; set; }

    public string? remarks { get; set; }

    public bool? is_active { get; set; }

    public string created_by { get; set; } = null!;

    public DateTime created_on { get; set; }

    public string? updated_by { get; set; }

    public DateTime? updated_on { get; set; }

    public virtual item_master? item_master { get; set; }

    public virtual purchase_order? purchase_order { get; set; }

    public virtual tax_group? tax_group { get; set; }
}
