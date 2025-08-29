using System;
using System.Collections.Generic;

namespace SGen.Scaffolding.Models;

public partial class tax_group
{
    public Guid tenant_id { get; set; }

    public Guid company_id { get; set; }

    public int tax_group_id { get; set; }

    public string? code { get; set; }

    public string? description { get; set; }

    public bool? is_active { get; set; }

    public string created_by { get; set; } = null!;

    public DateTime created_on { get; set; }

    public string? updated_by { get; set; }

    public DateTime? updated_on { get; set; }

    public virtual ICollection<item_master> item_masters { get; set; } = new List<item_master>();

    public virtual ICollection<purchase_order_detail> purchase_order_details { get; set; } = new List<purchase_order_detail>();

    public virtual ICollection<store_transaction> store_transactions { get; set; } = new List<store_transaction>();

    public virtual ICollection<tax_group_igst_detail> tax_group_igst_details { get; set; } = new List<tax_group_igst_detail>();

    public virtual ICollection<tax_group_sgst_detail> tax_group_sgst_details { get; set; } = new List<tax_group_sgst_detail>();
}
