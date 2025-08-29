using System;
using System.Collections.Generic;

namespace SGen.Models.Entities;

public partial class ProjectMaster
{
    public Guid TenantId { get; set; }

    public Guid CompanyId { get; set; }

    public int ProjectId { get; set; }

    public string? LoaNo { get; set; }

    public string? Name { get; set; }

    public decimal? Amount { get; set; }

    public string? Description { get; set; }

    public bool? IsActive { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
}
