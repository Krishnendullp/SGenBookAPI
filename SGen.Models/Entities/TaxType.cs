using System;
using System.Collections.Generic;

namespace SGen.Models.Entities;

public partial class TaxType
{
    public Guid TenantId { get; set; }

    public Guid CompanyId { get; set; }

    public int TaxTypeId { get; set; }

    public string? TaxName { get; set; }

    public decimal? TaxRate { get; set; }

    public bool? IsActive { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual ICollection<Tax> Taxes { get; set; } = new List<Tax>();
}
