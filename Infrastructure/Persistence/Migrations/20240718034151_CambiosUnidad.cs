using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    public partial class CambiosUnidad : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Copia temporalmente los datos existentes en una nueva columna
            migrationBuilder.AddColumn<byte[]>(
                name: "documento_temp",
                table: "unidad",
                type: "varbinary(max)",
                nullable: true);

            // Copia los datos de 'documento' a 'documento_temp'
            migrationBuilder.Sql(
                "UPDATE unidad SET documento_temp = CONVERT(varbinary(max), documento)");

            // Elimina la columna original
            migrationBuilder.DropColumn(
                name: "documento",
                table: "unidad");

            // Renombra la columna temporal a 'documento'
            migrationBuilder.RenameColumn(
                name: "documento_temp",
                table: "unidad",
                newName: "documento");

            // Agrega la nueva columna 'nombredocumento'
            migrationBuilder.AddColumn<string>(
                name: "nombredocumento",
                table: "unidad",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Copia temporalmente los datos existentes en una nueva columna
            migrationBuilder.AddColumn<string>(
                name: "documento_temp",
                table: "unidad",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            // Copia los datos de 'documento' a 'documento_temp'
            migrationBuilder.Sql(
                "UPDATE unidad SET documento_temp = CONVERT(nvarchar(200), documento)");

            // Elimina la columna original
            migrationBuilder.DropColumn(
                name: "documento",
                table: "unidad");

            // Renombra la columna temporal a 'documento'
            migrationBuilder.RenameColumn(
                name: "documento_temp",
                table: "unidad",
                newName: "documento");

            // Elimina la columna 'nombredocumento'
            migrationBuilder.DropColumn(
                name: "nombredocumento",
                table: "unidad");
        }
    }
}
