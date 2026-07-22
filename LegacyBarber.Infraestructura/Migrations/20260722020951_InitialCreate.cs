using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CapponeSistema.Infraestructura.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Barberos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Especialidad = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Avatar = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Barberos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClientesUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Password = table.Column<string>(type: "text", nullable: false),
                    Telefono = table.Column<string>(type: "text", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientesUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Servicios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Precio = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    DuracionMin = table.Column<int>(type: "integer", nullable: false),
                    Emoji = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servicios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HorariosBarbero",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BarberoId = table.Column<int>(type: "integer", nullable: false),
                    DiaSemana = table.Column<int>(type: "integer", nullable: false),
                    CampanaInicio = table.Column<TimeSpan>(type: "interval", nullable: false),
                    HoraInicio = table.Column<TimeSpan>(type: "interval", nullable: false),
                    HoraFin = table.Column<TimeSpan>(type: "interval", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HorariosBarbero", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HorariosBarbero_Barberos_BarberoId",
                        column: x => x.BarberoId,
                        principalTable: "Barberos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Citas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Codigo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    BarberoId = table.Column<int>(type: "integer", nullable: false),
                    ServicioId = table.Column<int>(type: "integer", nullable: false),
                    NombreCliente = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Telefono = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Fecha = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    HoraInicio = table.Column<TimeSpan>(type: "interval", nullable: false),
                    HoraFin = table.Column<TimeSpan>(type: "interval", nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Precio = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    FechaModifica = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ClienteId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Citas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Citas_Barberos_BarberoId",
                        column: x => x.BarberoId,
                        principalTable: "Barberos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Citas_Servicios_ServicioId",
                        column: x => x.ServicioId,
                        principalTable: "Servicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pagos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CitaId = table.Column<int>(type: "integer", nullable: false),
                    Metodo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Monto = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    FechaPago = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Observacion = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pagos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pagos_Citas_CitaId",
                        column: x => x.CitaId,
                        principalTable: "Citas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reseñas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CitaId = table.Column<int>(type: "integer", nullable: false),
                    BarberoId = table.Column<int>(type: "integer", nullable: false),
                    Calificacion = table.Column<byte>(type: "smallint", nullable: false),
                    Comentario = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    FechaReseña = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reseñas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reseñas_Barberos_BarberoId",
                        column: x => x.BarberoId,
                        principalTable: "Barberos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reseñas_Citas_CitaId",
                        column: x => x.CitaId,
                        principalTable: "Citas",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Barberos",
                columns: new[] { "Id", "Activo", "Avatar", "Especialidad", "FechaRegistro", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "👨‍🦱", "Especialista en cortes clásicos", new DateTime(2026, 7, 21, 21, 9, 51, 352, DateTimeKind.Local).AddTicks(3428), "Carlos López" },
                    { 2, true, "👨‍🦰", "Especialista en diseños modernos", new DateTime(2026, 7, 21, 21, 9, 51, 352, DateTimeKind.Local).AddTicks(3444), "Miguel Torres" }
                });

            migrationBuilder.InsertData(
                table: "Servicios",
                columns: new[] { "Id", "Activo", "Descripcion", "DuracionMin", "Emoji", "Nombre", "Precio" },
                values: new object[,]
                {
                    { 1, true, "El corte tradicional que nunca pasa de moda.", 30, "✂️", "Corte Clásico", 25.00m },
                    { 2, true, "Diseños frescos y actuales. Fade, undercut.", 45, "💈", "Corte Moderno", 30.00m },
                    { 3, true, "Perfilado y afeitado profesional de tu barba.", 20, "🧔", "Arreglo de Barba", 20.00m },
                    { 4, true, "La experiencia completa a precio especial.", 60, "💇‍♂️", "Combo Corte + Barba", 45.00m }
                });

            migrationBuilder.InsertData(
                table: "HorariosBarbero",
                columns: new[] { "Id", "BarberoId", "CampanaInicio", "DiaSemana", "HoraFin", "HoraInicio" },
                values: new object[,]
                {
                    { 1, 1, new TimeSpan(0, 0, 0, 0, 0), 1, new TimeSpan(0, 19, 30, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 2, 1, new TimeSpan(0, 0, 0, 0, 0), 2, new TimeSpan(0, 19, 30, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 3, 1, new TimeSpan(0, 0, 0, 0, 0), 3, new TimeSpan(0, 19, 30, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 4, 1, new TimeSpan(0, 0, 0, 0, 0), 4, new TimeSpan(0, 19, 30, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 5, 1, new TimeSpan(0, 0, 0, 0, 0), 5, new TimeSpan(0, 19, 30, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 6, 1, new TimeSpan(0, 0, 0, 0, 0), 6, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 7, 2, new TimeSpan(0, 0, 0, 0, 0), 1, new TimeSpan(0, 19, 30, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 8, 2, new TimeSpan(0, 0, 0, 0, 0), 2, new TimeSpan(0, 19, 30, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 9, 2, new TimeSpan(0, 0, 0, 0, 0), 3, new TimeSpan(0, 19, 30, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 10, 2, new TimeSpan(0, 0, 0, 0, 0), 4, new TimeSpan(0, 19, 30, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 11, 2, new TimeSpan(0, 0, 0, 0, 0), 5, new TimeSpan(0, 19, 30, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 12, 2, new TimeSpan(0, 0, 0, 0, 0), 6, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Citas_BarberoId_Fecha_HoraInicio",
                table: "Citas",
                columns: new[] { "BarberoId", "Fecha", "HoraInicio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Citas_ServicioId",
                table: "Citas",
                column: "ServicioId");

            migrationBuilder.CreateIndex(
                name: "IX_HorariosBarbero_BarberoId",
                table: "HorariosBarbero",
                column: "BarberoId");

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_CitaId",
                table: "Pagos",
                column: "CitaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reseñas_BarberoId",
                table: "Reseñas",
                column: "BarberoId");

            migrationBuilder.CreateIndex(
                name: "IX_Reseñas_CitaId",
                table: "Reseñas",
                column: "CitaId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientesUsers");

            migrationBuilder.DropTable(
                name: "HorariosBarbero");

            migrationBuilder.DropTable(
                name: "Pagos");

            migrationBuilder.DropTable(
                name: "Reseñas");

            migrationBuilder.DropTable(
                name: "Citas");

            migrationBuilder.DropTable(
                name: "Barberos");

            migrationBuilder.DropTable(
                name: "Servicios");
        }
    }
}
