using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyecto_DSW_y_DAW_Backaend.Migrations
{
    /// <inheritdoc />
    public partial class RelacionProductoCategoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Conserva las categorías que estaban guardadas como texto en Productos.
            migrationBuilder.Sql("""
                INSERT INTO "Categorias" ("Nombre", "Descripcion", "Activo")
                SELECT DISTINCT
                    CASE
                        WHEN NULLIF(BTRIM(producto."Categoria"), '') IS NULL THEN 'Sin categoría'
                        ELSE BTRIM(producto."Categoria")
                    END,
                    '',
                    TRUE
                FROM "Productos" AS producto
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM "Categorias" AS categoria
                    WHERE categoria."Nombre" = CASE
                        WHEN NULLIF(BTRIM(producto."Categoria"), '') IS NULL THEN 'Sin categoría'
                        ELSE BTRIM(producto."Categoria")
                    END
                );
                """);

            migrationBuilder.AddColumn<int>(
                name: "CategoriaId",
                table: "Productos",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE "Productos" AS producto
                SET "CategoriaId" = categoria."Id"
                FROM "Categorias" AS categoria
                WHERE categoria."Nombre" = CASE
                    WHEN NULLIF(BTRIM(producto."Categoria"), '') IS NULL THEN 'Sin categoría'
                    ELSE BTRIM(producto."Categoria")
                END;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "CategoriaId",
                table: "Productos",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Stock",
                table: "Productos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Productos_CategoriaId",
                table: "Productos",
                column: "CategoriaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_Categorias_CategoriaId",
                table: "Productos",
                column: "CategoriaId",
                principalTable: "Categorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.DropColumn(
                name: "Categoria",
                table: "Productos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Productos_Categorias_CategoriaId",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_Productos_CategoriaId",
                table: "Productos");

            migrationBuilder.AddColumn<string>(
                name: "Categoria",
                table: "Productos",
                type: "text",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE "Productos" AS producto
                SET "Categoria" = categoria."Nombre"
                FROM "Categorias" AS categoria
                WHERE categoria."Id" = producto."CategoriaId";
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Categoria",
                table: "Productos",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "CategoriaId",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "Stock",
                table: "Productos");
        }
    }
}
