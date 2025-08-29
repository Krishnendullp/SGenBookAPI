using System;
using System.Collections.Generic;

namespace SGen.Scaffolding.Models;

public partial class supplier_master
{
    public Guid tenant_id { get; set; }

    public Guid company_id { get; set; }

    public int supplier_id { get; set; }

    public string? supplier_code { get; set; }

    public string supplier_name { get; set; } = null!;

    public string? contact_person { get; set; }

    public string? phone { get; set; }

    public string? email { get; set; }

    public string? address { get; set; }

    public string? city { get; set; }

    public string? state { get; set; }

    public string? pincode { get; set; }

    public string? country { get; set; }

    public string? gst_number { get; set; }

    public bool is_active { get; set; }

    public string created_by { get; set; } = null!;

    public DateTime created_on { get; set; }

    public string? updated_by { get; set; }

    public DateTime? updated_on { get; set; }

    public virtual ICollection<purchase_order> purchase_orders { get; set; } = new List<purchase_order>();
}
