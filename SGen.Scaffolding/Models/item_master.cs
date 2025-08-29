using System;
using System.Collections.Generic;

namespace SGen.Scaffolding.Models;

public partial class item_master
{
    public Guid tenant_id { get; set; }

    public Guid company_id { get; set; }

    public int item_id { get; set; }

    public int? unit_mapping_id { get; set; }

    public int? category_id { get; set; }

    public int? tax_group_id { get; set; }

    public string? name { get; set; }

    public string? hsn_code { get; set; }

    public decimal? rate { get; set; }

    public decimal? gst_percent { get; set; }

    public bool is_active { get; set; }

    public string created_by { get; set; } = null!;

    public DateTime created_on { get; set; }

    public string? updated_by { get; set; }

    public DateTime? updated_on { get; set; }

    public virtual item_unit_mapping? item_unit_mapping { get; set; }

    public virtual ICollection<purchase_order_detail> purchase_order_details { get; set; } = new List<purchase_order_detail>();

    public virtual ICollection<store_transaction> store_transactions { get; set; } = new List<store_transaction>();

    public virtual tax_group? tax_group { get; set; }
}
