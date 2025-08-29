using System;
using System.Collections.Generic;

namespace SGen.Models.Entities;

public partial class StoreTransaction
{
    public Guid TenantId { get; set; }

    public Guid CompanyId { get; set; }

    public int StoreId { get; set; }

    public int PoId { get; set; }

    public int ItemId { get; set; }

    public int TaxGroupId { get; set; }

    public string? TransactionType { get; set; }

    public DateTime? TransactionDate { get; set; }

    public int? Qty { get; set; }

    public decimal? Price { get; set; }

    public decimal? Total { get; set; }

    public string? Remarks { get; set; }

    public bool? Is_Active { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual ItemMaster ItemMaster { get; set; } = null!;

    public virtual PurchaseOrder PurchaseOrder { get; set; } = null!;

    public virtual ICollection<StoreTransactionTax> StoreTransactionTaxes { get; set; } = new List<StoreTransactionTax>();

    public virtual TaxGroup TaxGroup { get; set; } = null!;
}
