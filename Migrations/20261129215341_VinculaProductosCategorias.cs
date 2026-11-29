using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace online_store_backend.Migrations
{
    /// <inheritdoc />
    public partial class VinculaProductosCategorias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoriaId",
                table: "Productos",
                type: "integer",
                nullable: true);

            // Vincula los productos existentes a partir del nombre que ya tenían.
            migrationBuilder.Sql("""
                INSERT INTO "Categorias" ("Nombre", "Descripcion", "Activo")
                SELECT DISTINCT
                    COALESCE(NULLIF(BTRIM(p."Categoria"), ''), 'Sin categoría'),
                    '', TRUE
                FROM "Productos" AS p
                ON CONFLICT ("Nombre") DO NOTHING;

                UPDATE "Productos" AS p
                SET "CategoriaId" = c."Id"
                FROM "Categorias" AS c
                WHERE c."Nombre" = COALESCE(NULLIF(BTRIM(p."Categoria"), ''), 'Sin categoría');
                """);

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

            migrationBuilder.DropColumn(
                name: "CategoriaId",
                table: "Productos");
        }
    }
}
