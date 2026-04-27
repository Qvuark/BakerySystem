using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bakery.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ingredients",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(
                        type: "character varying(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    unit = table.Column<string>(
                        type: "character varying(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    stock_quantity = table.Column<decimal>(
                        type: "numeric(10,3)",
                        precision: 10,
                        scale: 3,
                        nullable: false
                    ),
                    min_stock = table.Column<decimal>(
                        type: "numeric(10,3)",
                        precision: 10,
                        scale: 3,
                        nullable: false
                    ),
                    price_per_unit = table.Column<decimal>(
                        type: "numeric(10,4)",
                        precision: 10,
                        scale: 4,
                        nullable: false
                    ),
                    created_at = table.Column<DateTimeOffset>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                    updated_at = table.Column<DateTimeOffset>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ingredients", x => x.id);
                    table.CheckConstraint("CK_ingredients_min_stock", "min_stock >= 0");
                    table.CheckConstraint("CK_ingredients_price_per_unit", "price_per_unit >= 0");
                    table.CheckConstraint("CK_ingredients_stock_quantity", "stock_quantity >= 0");
                }
            );

            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(
                        type: "character varying(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    description = table.Column<string>(type: "text", nullable: true),
                    price = table.Column<decimal>(
                        type: "numeric(10,2)",
                        precision: 10,
                        scale: 2,
                        nullable: false
                    ),
                    prep_time_minutes = table.Column<int>(type: "integer", nullable: false),
                    image_url = table.Column<string>(type: "text", nullable: true),
                    is_available = table.Column<bool>(type: "boolean", nullable: false),
                    is_archived = table.Column<bool>(
                        type: "boolean",
                        nullable: false,
                        defaultValue: false
                    ),
                    created_at = table.Column<DateTimeOffset>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                    updated_at = table.Column<DateTimeOffset>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_products", x => x.id);
                    table.CheckConstraint("CK_products_prep_time", "prep_time_minutes > 0");
                    table.CheckConstraint("CK_products_price", "price > 0");
                }
            );

            migrationBuilder.CreateTable(
                name: "promo_codes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(
                        type: "character varying(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    discount_percent = table.Column<decimal>(
                        type: "numeric(5,2)",
                        precision: 5,
                        scale: 2,
                        nullable: false
                    ),
                    valid_from = table.Column<DateOnly>(type: "date", nullable: false),
                    valid_to = table.Column<DateOnly>(type: "date", nullable: false),
                    max_uses = table.Column<int>(type: "integer", nullable: false),
                    current_uses = table.Column<int>(
                        type: "integer",
                        nullable: false,
                        defaultValue: 0
                    ),
                    is_active = table.Column<bool>(
                        type: "boolean",
                        nullable: false,
                        defaultValue: true
                    ),
                    created_at = table.Column<DateTimeOffset>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_promo_codes", x => x.id);
                    table.CheckConstraint("CK_promocodes_dates", "valid_to >= valid_from");
                    table.CheckConstraint(
                        "CK_promocodes_discount",
                        "discount_percent >= 1 AND discount_percent <= 100"
                    );
                    table.CheckConstraint(
                        "CK_promocodes_uses",
                        "current_uses >= 0 AND max_uses >= 0 AND current_uses <= max_uses"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "product_ingredients",
                columns: table => new
                {
                    product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ingredient_id = table.Column<Guid>(type: "uuid", nullable: false),
                    quantity = table.Column<decimal>(
                        type: "numeric(10,3)",
                        precision: 10,
                        scale: 3,
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "pk_product_ingredients",
                        x => new { x.product_id, x.ingredient_id }
                    );
                    table.CheckConstraint("CK_product_ingredients_quantity", "quantity > 0");
                    table.ForeignKey(
                        name: "fk_product_ingredients_ingredients_ingredient_id",
                        column: x => x.ingredient_id,
                        principalTable: "ingredients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_product_ingredients_products_product_id",
                        column: x => x.product_id,
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "orders",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_name = table.Column<string>(
                        type: "character varying(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    customer_phone = table.Column<string>(
                        type: "character varying(20)",
                        maxLength: 20,
                        nullable: false
                    ),
                    status = table.Column<string>(
                        type: "character varying(50)",
                        maxLength: 50,
                        nullable: false,
                        defaultValue: "New"
                    ),
                    total_price = table.Column<decimal>(
                        type: "numeric(10,2)",
                        precision: 10,
                        scale: 2,
                        nullable: false
                    ),
                    discount_amount = table.Column<decimal>(
                        type: "numeric(10,2)",
                        precision: 10,
                        scale: 2,
                        nullable: false,
                        defaultValue: 0m
                    ),
                    final_price = table.Column<decimal>(
                        type: "numeric(10,2)",
                        precision: 10,
                        scale: 2,
                        nullable: false
                    ),
                    promo_code_id = table.Column<Guid>(type: "uuid", nullable: true),
                    estimated_ready_at = table.Column<DateTimeOffset>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                    created_at = table.Column<DateTimeOffset>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                    updated_at = table.Column<DateTimeOffset>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_orders", x => x.id);
                    table.CheckConstraint(
                        "CK_orders_estimated_ready",
                        "estimated_ready_at >= created_at"
                    );
                    table.CheckConstraint(
                        "CK_orders_prices",
                        "total_price > 0 AND discount_amount >= 0 AND final_price > 0 "
                    );
                    table.ForeignKey(
                        name: "fk_orders_promo_codes_promo_code_id",
                        column: x => x.promo_code_id,
                        principalTable: "promo_codes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "inventory_audit_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ingredient_id = table.Column<Guid>(type: "uuid", nullable: false),
                    operation = table.Column<string>(
                        type: "character varying(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    quantity_delta = table.Column<decimal>(
                        type: "numeric(10,3)",
                        precision: 10,
                        scale: 3,
                        nullable: false
                    ),
                    stock_before = table.Column<decimal>(
                        type: "numeric(10,3)",
                        precision: 10,
                        scale: 3,
                        nullable: false
                    ),
                    stock_after = table.Column<decimal>(
                        type: "numeric(10,3)",
                        precision: 10,
                        scale: 3,
                        nullable: false
                    ),
                    order_id = table.Column<Guid>(type: "uuid", nullable: true),
                    note = table.Column<string>(
                        type: "character varying(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    created_at = table.Column<DateTimeOffset>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventory_audit_logs", x => x.id);
                    table.ForeignKey(
                        name: "fk_inventory_audit_logs_ingredients_ingredient_id",
                        column: x => x.ingredient_id,
                        principalTable: "ingredients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_inventory_audit_logs_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "order_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    quantity = table.Column<int>(type: "integer", nullable: false),
                    price_at_order = table.Column<decimal>(
                        type: "numeric(10,2)",
                        precision: 10,
                        scale: 2,
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_order_items", x => x.id);
                    table.CheckConstraint("CK_order_items_price", "price_at_order > 0");
                    table.CheckConstraint("CK_order_items_quantity", "quantity > 0");
                    table.ForeignKey(
                        name: "fk_order_items_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_order_items_products_product_id",
                        column: x => x.product_id,
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "ix_ingredients_name",
                table: "ingredients",
                column: "name",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "idx_audit_created",
                table: "inventory_audit_logs",
                column: "created_at"
            );

            migrationBuilder.CreateIndex(
                name: "idx_audit_ingredient",
                table: "inventory_audit_logs",
                column: "ingredient_id"
            );

            migrationBuilder.CreateIndex(
                name: "idx_audit_order",
                table: "inventory_audit_logs",
                column: "order_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_order_items_order_id",
                table: "order_items",
                column: "order_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_order_items_product_id",
                table: "order_items",
                column: "product_id"
            );

            migrationBuilder.CreateIndex(
                name: "idx_orders_created_at",
                table: "orders",
                column: "created_at"
            );

            migrationBuilder.CreateIndex(
                name: "idx_orders_customer_phone",
                table: "orders",
                column: "customer_phone"
            );

            migrationBuilder.CreateIndex(
                name: "idx_orders_status",
                table: "orders",
                column: "status"
            );

            migrationBuilder.CreateIndex(
                name: "ix_orders_promo_code_id",
                table: "orders",
                column: "promo_code_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_product_ingredients_ingredient_id",
                table: "product_ingredients",
                column: "ingredient_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_promo_codes_code",
                table: "promo_codes",
                column: "code",
                unique: true
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "inventory_audit_logs");

            migrationBuilder.DropTable(name: "order_items");

            migrationBuilder.DropTable(name: "product_ingredients");

            migrationBuilder.DropTable(name: "orders");

            migrationBuilder.DropTable(name: "ingredients");

            migrationBuilder.DropTable(name: "products");

            migrationBuilder.DropTable(name: "promo_codes");
        }
    }
}
