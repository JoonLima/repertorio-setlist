using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repertorio.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "musicas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nome = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Tom = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Bpm = table.Column<int>(type: "integer", nullable: true),
                    Categoria = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Observacoes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Favorito = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_musicas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "setlists",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nome = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_setlists", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "setlist_musicas",
                columns: table => new
                {
                    SetlistId = table.Column<Guid>(type: "uuid", nullable: false),
                    MusicaId = table.Column<Guid>(type: "uuid", nullable: false),
                    Ordem = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_setlist_musicas", x => new { x.SetlistId, x.MusicaId });
                    table.ForeignKey(
                        name: "FK_setlist_musicas_musicas_MusicaId",
                        column: x => x.MusicaId,
                        principalTable: "musicas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_setlist_musicas_setlists_SetlistId",
                        column: x => x.SetlistId,
                        principalTable: "setlists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_setlist_musicas_MusicaId",
                table: "setlist_musicas",
                column: "MusicaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "setlist_musicas");

            migrationBuilder.DropTable(
                name: "musicas");

            migrationBuilder.DropTable(
                name: "setlists");
        }
    }
}
