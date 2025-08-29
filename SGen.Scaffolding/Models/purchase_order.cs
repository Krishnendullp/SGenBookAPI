using System;
using System.Collections.Generic;

namespace SGen.Scaffolding.Models;

public partial class purchase_order
{
    public Guid tenant_id { get; set; }

    public Guid company_id { get; set; }

    public int po_id { get; set; }

    public int project_id { get; set; }

    public int supplier_id { get; set; }

    public string? po_no { get; set; }

    public DateTime? po_date { get; set; }

    public decimal? total_amount { get; set; }

    public decimal? total_discount { get; set; }

    public decimal? total_tax { get; set; }

    public decimal? net_amount { get; set; }

    public decimal? round_off { get; set; }

    public string? status { get; set; }

    public string? remarks { get; set; }

    public bool? is_active { get; set; }

    public string created_by { get; set; } = null!;

    public DateTime created_on { get; set; }

    public string? updated_by { get; set; }

    public DateTime? updated_on { get; set; }

    public virtual project_master project_master { get; set; } = null!;

    public virtual ICollection<purchase_order_detail> purchase_order_details { get; set; } = new List<purchase_order_detail>();

    public virtual ICollection<store_transaction> store_transactions { get; set; } = new List<store_transaction>();

    public virtual supplier_master supplier_master { get; set; } = null!;
}
