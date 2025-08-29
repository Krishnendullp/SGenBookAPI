using System;
using System.Collections.Generic;

namespace SGen.Scaffolding.Models;

public partial class project_master
{
    public Guid tenant_id { get; set; }

    public Guid company_id { get; set; }

    public int project_id { get; set; }

    public string? loa_no { get; set; }

    public string? name { get; set; }

    public decimal? amount { get; set; }

    public bool? is_active { get; set; }

    public string created_by { get; set; } = null!;

    public DateTime created_on { get; set; }

    public string? updated_by { get; set; }

    public DateTime? updated_on { get; set; }

    public string? description { get; set; }

    public virtual ICollection<purchase_order> purchase_orders { get; set; } = new List<purchase_order>();
}
