using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduServer_Plataform.Migrations
{
    /// <inheritdoc />
    public partial class secuanciaUserSecuenciaUniquestarta1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RestartSequence(
                name: "UserSecuenciaUnique",
                startValue: 1L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RestartSequence(
                name: "UserSecuenciaUnique",
                startValue: 50L);
        }
    }
}
