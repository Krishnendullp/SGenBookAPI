using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGen.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Initial_Catalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "project_master",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    company_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    project_id = table.Column<int>(type: "int", nullable: false),
                    code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    created_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime", nullable: false),
                    updated_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_project_master", x => new { x.tenant_id, x.company_id, x.project_id });
                });

            migrationBuilder.CreateTable(
                name: "tax_group",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    company_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tax_group_id = table.Column<int>(type: "int", nullable: false),
                    code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    created_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime", nullable: false),
                    updated_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tax_group", x => new { x.tenant_id, x.company_id, x.tax_group_id });
                });

            migrationBuilder.CreateTable(
                name: "tax_type",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    company_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tax_type_id = table.Column<int>(type: "int", nullable: false),
                    tax_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    tax_rate = table.Column<decimal>(type: "decimal(6,3)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    created_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime", nullable: false),
                    updated_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tax_types", x => new { x.tenant_id, x.company_id, x.tax_type_id });
                });

            migrationBuilder.CreateTable(
                name: "unit",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    company_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    unit_id = table.Column<int>(type: "int", nullable: false),
                    UnitMappingId = table.Column<int>(type: "int", nullable: true),
                    unit_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    conversion_value = table.Column<decimal>(type: "decimal(6,3)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime", unicode: false, maxLength: 50, nullable: false),
                    updated_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_unit", x => new { x.tenant_id, x.company_id, x.unit_id });
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "purchase_order",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    company_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    po_id = table.Column<int>(type: "int", nullable: false),
                    ProjectId = table.Column<int>(type: "int", nullable: false),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    po_no = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    po_date = table.Column<DateTime>(type: "datetime", nullable: true),
                    total_amount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    total_discount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    total_tax = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    net_amount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    round_off = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    status = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    remarks = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    created_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime", nullable: false),
                    updated_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_purchase_order", x => new { x.tenant_id, x.company_id, x.po_id });
                    table.ForeignKey(
                        name: "FK_po_order_project",
                        columns: x => new { x.tenant_id, x.company_id, x.ProjectId },
                        principalTable: "project_master",
                        principalColumns: new[] { "tenant_id", "company_id", "project_id" });
                });

            migrationBuilder.CreateTable(
                name: "tax",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    company_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tax_id = table.Column<int>(type: "int", nullable: false),
                    TaxTypeId = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    rate = table.Column<decimal>(type: "decimal(6,3)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    Created_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime", nullable: false),
                    updated_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    udated_on = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_taxs", x => new { x.tenant_id, x.company_id, x.tax_id });
                    table.ForeignKey(
                        name: "FK_tax_tax_type",
                        columns: x => new { x.tenant_id, x.company_id, x.TaxTypeId },
                        principalTable: "tax_type",
                        principalColumns: new[] { "tenant_id", "company_id", "tax_type_id" });
                });

            migrationBuilder.CreateTable(
                name: "item_unit_mapping",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    company_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    unit_mapping_id = table.Column<int>(type: "int", nullable: false),
                    UnitId = table.Column<int>(type: "int", nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: true),
                    IsDefault = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    created_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime", nullable: false),
                    updated_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_unit_mapping", x => new { x.tenant_id, x.company_id, x.unit_mapping_id });
                    table.ForeignKey(
                        name: "FK_unit_mapping_to_unit",
                        columns: x => new { x.tenant_id, x.company_id, x.UnitId },
                        principalTable: "unit",
                        principalColumns: new[] { "tenant_id", "company_id", "unit_id" });
                });

            migrationBuilder.CreateTable(
                name: "tax_group_igst_detail",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    company_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    id = table.Column<int>(type: "int", nullable: false),
                    TaxGroupId = table.Column<int>(type: "int", nullable: false),
                    TaxId = table.Column<int>(type: "int", nullable: true),
                    SerialNo = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    created_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime", nullable: false),
                    updated_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tax_group_igst_detail", x => new { x.tenant_id, x.company_id, x.id });
                    table.ForeignKey(
                        name: "FK_tax_group_igst_detail_group",
                        columns: x => new { x.tenant_id, x.company_id, x.TaxGroupId },
                        principalTable: "tax_group",
                        principalColumns: new[] { "tenant_id", "company_id", "tax_group_id" });
                    table.ForeignKey(
                        name: "FK_tax_group_igst_tax",
                        columns: x => new { x.tenant_id, x.company_id, x.TaxId },
                        principalTable: "tax",
                        principalColumns: new[] { "tenant_id", "company_id", "tax_id" });
                });

            migrationBuilder.CreateTable(
                name: "tax_group_sgst_detail",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    company_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    id = table.Column<int>(type: "int", nullable: false),
                    TaxGroupId = table.Column<int>(type: "int", nullable: false),
                    TaxId = table.Column<int>(type: "int", nullable: true),
                    SerialNo = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    created_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime", nullable: false),
                    updated_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tax_group_sgst_detail", x => new { x.tenant_id, x.company_id, x.id });
                    table.ForeignKey(
                        name: "FK_tax_group_sgst_detail_group",
                        columns: x => new { x.tenant_id, x.company_id, x.TaxGroupId },
                        principalTable: "tax_group",
                        principalColumns: new[] { "tenant_id", "company_id", "tax_group_id" });
                    table.ForeignKey(
                        name: "FK_tax_group_sgst_tax",
                        columns: x => new { x.tenant_id, x.company_id, x.TaxId },
                        principalTable: "tax",
                        principalColumns: new[] { "tenant_id", "company_id", "tax_id" });
                });

            migrationBuilder.CreateTable(
                name: "item_master",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    company_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    item_id = table.Column<int>(type: "int", nullable: false),
                    UnitMappingId = table.Column<int>(type: "int", nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: true),
                    TaxGroupId = table.Column<int>(type: "int", nullable: true),
                    hsn_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    rate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    gst_percent = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    created_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime", nullable: false),
                    updated_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_item_master", x => new { x.tenant_id, x.company_id, x.item_id });
                    table.ForeignKey(
                        name: "FK_item_master_tax_group",
                        columns: x => new { x.tenant_id, x.company_id, x.TaxGroupId },
                        principalTable: "tax_group",
                        principalColumns: new[] { "tenant_id", "company_id", "tax_group_id" });
                    table.ForeignKey(
                        name: "FK_item_master_unit_mapping",
                        columns: x => new { x.tenant_id, x.company_id, x.UnitMappingId },
                        principalTable: "item_unit_mapping",
                        principalColumns: new[] { "tenant_id", "company_id", "unit_mapping_id" });
                });

            migrationBuilder.CreateTable(
                name: "purchase_order_detail",
                columns: table => new
                {
                    tenant_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    company_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    po_detail_id = table.Column<int>(type: "int", nullable: false),
                    PoId = table.Column<int>(type: "int", nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: true),
                    TaxGroupId = table.Column<int>(type: "int", nullable: true),
                    Qty = table.Column<int>(type: "int", nullable: true),
                    rate = table.Column<decimal>(type: "decimal(6,2)", nullable: true),
                    gross_amount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    net_amount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    remarks = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    created_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime", nullable: false),
                    updated_by = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_purchase_order_detail", x => new { x.tenant_id, x.company_id, x.po_detail_id });
                    table.ForeignKey(
                        name: "FK_po_detail_tax_group",
                        columns: x => new { x.tenant_id, x.company_id, x.TaxGroupId },
                        principalTable: "tax_group",
                        principalColumns: new[] { "tenant_id", "company_id", "tax_group_id" });
                    table.ForeignKey(
                        name: "FK_po_order_detail",
                        columns: x => new { x.tenant_id, x.company_id, x.PoId },
                        principalTable: "purchase_order",
                        principalColumns: new[] { "tenant_id", "company_id", "po_id" });
                    table.ForeignKey(
                        name: "FK_purchase_order_detail_item",
                        columns: x => new { x.tenant_id, x.company_id, x.ItemId },
                        principalTable: "item_master",
                        principalColumns: new[] { "tenant_id", "company_id", "item_id" });
                });

            migrationBuilder.CreateIndex(
                name: "IX_item_master_tenant_id_company_id_TaxGroupId",
                table: "item_master",
                columns: new[] { "tenant_id", "company_id", "TaxGroupId" });

            migrationBuilder.CreateIndex(
                name: "IX_item_master_tenant_id_company_id_UnitMappingId",
                table: "item_master",
                columns: new[] { "tenant_id", "company_id", "UnitMappingId" });

            migrationBuilder.CreateIndex(
                name: "IX_item_unit_mapping_tenant_id_company_id_UnitId",
                table: "item_unit_mapping",
                columns: new[] { "tenant_id", "company_id", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_purchase_order_tenant_id_company_id_ProjectId",
                table: "purchase_order",
                columns: new[] { "tenant_id", "company_id", "ProjectId" });

            migrationBuilder.CreateIndex(
                name: "IX_purchase_order_detail_tenant_id_company_id_ItemId",
                table: "purchase_order_detail",
                columns: new[] { "tenant_id", "company_id", "ItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_purchase_order_detail_tenant_id_company_id_PoId",
                table: "purchase_order_detail",
                columns: new[] { "tenant_id", "company_id", "PoId" });

            migrationBuilder.CreateIndex(
                name: "IX_purchase_order_detail_tenant_id_company_id_TaxGroupId",
                table: "purchase_order_detail",
                columns: new[] { "tenant_id", "company_id", "TaxGroupId" });

            migrationBuilder.CreateIndex(
                name: "IX_tax_tenant_id_company_id_TaxTypeId",
                table: "tax",
                columns: new[] { "tenant_id", "company_id", "TaxTypeId" });

            migrationBuilder.CreateIndex(
                name: "IX_tax_group_igst_detail_tenant_id_company_id_TaxGroupId",
                table: "tax_group_igst_detail",
                columns: new[] { "tenant_id", "company_id", "TaxGroupId" });

            migrationBuilder.CreateIndex(
                name: "IX_tax_group_igst_detail_tenant_id_company_id_TaxId",
                table: "tax_group_igst_detail",
                columns: new[] { "tenant_id", "company_id", "TaxId" });

            migrationBuilder.CreateIndex(
                name: "IX_tax_group_sgst_detail_tenant_id_company_id_TaxGroupId",
                table: "tax_group_sgst_detail",
                columns: new[] { "tenant_id", "company_id", "TaxGroupId" });

            migrationBuilder.CreateIndex(
                name: "IX_tax_group_sgst_detail_tenant_id_company_id_TaxId",
                table: "tax_group_sgst_detail",
                columns: new[] { "tenant_id", "company_id", "TaxId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "purchase_order_detail");

            migrationBuilder.DropTable(
                name: "tax_group_igst_detail");

            migrationBuilder.DropTable(
                name: "tax_group_sgst_detail");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "purchase_order");

            migrationBuilder.DropTable(
                name: "item_master");

            migrationBuilder.DropTable(
                name: "tax");

            migrationBuilder.DropTable(
                name: "project_master");

            migrationBuilder.DropTable(
                name: "tax_group");

            migrationBuilder.DropTable(
                name: "item_unit_mapping");

            migrationBuilder.DropTable(
                name: "tax_type");

            migrationBuilder.DropTable(
                name: "unit");
        }
    }
}
