using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RpgApi.Migrations
{
    /// <inheritdoc />
    public partial class MigracaoTabelaDisputas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TB_DISPUTAS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Dt_Disputa = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AtacanteId = table.Column<int>(type: "int", nullable: false),
                    OponenteId = table.Column<int>(type: "int", nullable: false),
                    Tx_Narracao = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_DISPUTAS", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "TB_PERSONAGENS",
                keyColumn: "Id",
                keyValue: 2,
                column: "UsuarioId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "TB_PERSONAGENS",
                keyColumn: "Id",
                keyValue: 3,
                column: "UsuarioId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "TB_PERSONAGENS",
                keyColumn: "Id",
                keyValue: 4,
                column: "UsuarioId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "TB_PERSONAGENS",
                keyColumn: "Id",
                keyValue: 5,
                column: "UsuarioId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "TB_PERSONAGENS",
                keyColumn: "Id",
                keyValue: 6,
                column: "UsuarioId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "TB_PERSONAGENS",
                keyColumn: "Id",
                keyValue: 7,
                column: "UsuarioId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "TB_USUARIOS",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "PasswordHash", "PasswordSalt" },
                values: new object[] { new byte[] { 93, 238, 27, 210, 131, 25, 219, 216, 73, 23, 225, 1, 142, 184, 30, 50, 182, 124, 89, 163, 209, 195, 130, 60, 203, 226, 119, 79, 220, 148, 155, 196, 117, 43, 20, 199, 3, 2, 87, 57, 95, 137, 166, 147, 3, 149, 203, 8, 146, 165, 126, 184, 219, 223, 216, 87, 146, 136, 239, 150, 171, 175, 77, 18 }, new byte[] { 126, 27, 163, 89, 167, 254, 94, 24, 103, 255, 120, 248, 59, 46, 71, 241, 84, 191, 79, 134, 251, 250, 231, 32, 134, 25, 179, 152, 217, 148, 99, 58, 114, 234, 163, 254, 163, 29, 67, 117, 186, 94, 45, 206, 75, 160, 178, 46, 211, 185, 161, 96, 12, 113, 113, 1, 2, 91, 53, 189, 131, 126, 18, 19, 206, 216, 114, 244, 7, 2, 255, 20, 38, 48, 68, 206, 40, 144, 177, 235, 17, 112, 64, 245, 192, 199, 212, 144, 44, 75, 98, 66, 218, 95, 30, 209, 199, 35, 72, 47, 92, 188, 110, 19, 220, 188, 25, 62, 6, 61, 255, 91, 130, 133, 5, 111, 106, 32, 10, 159, 102, 202, 90, 39, 58, 117, 165, 41 } });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TB_DISPUTAS");

            migrationBuilder.UpdateData(
                table: "TB_PERSONAGENS",
                keyColumn: "Id",
                keyValue: 2,
                column: "UsuarioId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "TB_PERSONAGENS",
                keyColumn: "Id",
                keyValue: 3,
                column: "UsuarioId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "TB_PERSONAGENS",
                keyColumn: "Id",
                keyValue: 4,
                column: "UsuarioId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "TB_PERSONAGENS",
                keyColumn: "Id",
                keyValue: 5,
                column: "UsuarioId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "TB_PERSONAGENS",
                keyColumn: "Id",
                keyValue: 6,
                column: "UsuarioId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "TB_PERSONAGENS",
                keyColumn: "Id",
                keyValue: 7,
                column: "UsuarioId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "TB_USUARIOS",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "PasswordHash", "PasswordSalt" },
                values: new object[] { new byte[] { 39, 96, 75, 37, 191, 131, 180, 133, 38, 20, 137, 103, 250, 51, 218, 94, 32, 146, 123, 151, 105, 137, 154, 93, 119, 52, 12, 252, 100, 2, 64, 11, 206, 52, 104, 180, 127, 43, 87, 60, 233, 241, 224, 95, 193, 60, 208, 93, 9, 22, 29, 192, 40, 110, 9, 14, 89, 97, 85, 219, 133, 129, 252, 198 }, new byte[] { 129, 215, 199, 157, 227, 30, 61, 117, 207, 233, 180, 110, 156, 166, 10, 130, 201, 64, 45, 191, 82, 194, 248, 147, 154, 211, 152, 79, 251, 179, 248, 99, 228, 232, 126, 222, 227, 196, 229, 47, 123, 236, 78, 150, 166, 248, 100, 143, 254, 120, 181, 104, 181, 57, 209, 219, 254, 199, 192, 152, 65, 66, 134, 53, 86, 72, 127, 181, 22, 147, 225, 23, 22, 34, 252, 58, 186, 177, 184, 140, 103, 166, 102, 231, 15, 22, 254, 209, 39, 236, 74, 16, 25, 85, 30, 42, 162, 46, 99, 240, 178, 93, 161, 93, 176, 249, 217, 71, 87, 26, 185, 186, 55, 15, 23, 239, 76, 5, 105, 65, 221, 66, 109, 142, 85, 213, 28, 1 } });
        }
    }
}
