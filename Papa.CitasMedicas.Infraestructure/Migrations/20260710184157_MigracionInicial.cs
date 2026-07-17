using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Papa.CitasMedicas.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class MigracionInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "citasmedicas");

            migrationBuilder.CreateTable(
                name: "especialidad",
                schema: "citasmedicas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    descripcion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    estado = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    usuario_creacion = table.Column<int>(type: "integer", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    usuario_actualizacion = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_especialidad", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "paciente",
                schema: "citasmedicas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo_documento = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    numero_documento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    apellido_paterno = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    apellido_materno = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    nombres = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    correo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    celular_codigo_pais = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    celular_numero = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    estado = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    usuario_creacion = table.Column<int>(type: "integer", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    usuario_actualizacion = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_paciente", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "medico",
                schema: "citasmedicas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo_documento = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    numero_documento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    apellido_paterno = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    apellido_materno = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    nombres = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    especialidad_id = table.Column<Guid>(type: "uuid", nullable: false),
                    estado = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    usuario_creacion = table.Column<int>(type: "integer", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    usuario_actualizacion = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medico", x => x.id);
                    table.ForeignKey(
                        name: "FK_medico_especialidad_especialidad_id",
                        column: x => x.especialidad_id,
                        principalSchema: "citasmedicas",
                        principalTable: "especialidad",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cita",
                schema: "citasmedicas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    paciente_id = table.Column<Guid>(type: "uuid", nullable: false),
                    medico_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha_inicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_fin = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    estado_cita = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    costo = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    estado = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    usuario_creacion = table.Column<int>(type: "integer", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    usuario_actualizacion = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cita", x => x.id);
                    table.ForeignKey(
                        name: "FK_cita_medico_medico_id",
                        column: x => x.medico_id,
                        principalSchema: "citasmedicas",
                        principalTable: "medico",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cita_paciente_paciente_id",
                        column: x => x.paciente_id,
                        principalSchema: "citasmedicas",
                        principalTable: "paciente",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "horario_atencion",
                schema: "citasmedicas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    medico_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fecha_inicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_fin = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    esta_disponible = table.Column<bool>(type: "boolean", nullable: false),
                    estado = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    usuario_creacion = table.Column<int>(type: "integer", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    usuario_actualizacion = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_horario_atencion", x => x.id);
                    table.ForeignKey(
                        name: "FK_horario_atencion_medico_medico_id",
                        column: x => x.medico_id,
                        principalSchema: "citasmedicas",
                        principalTable: "medico",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pago",
                schema: "citasmedicas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    cita_id = table.Column<Guid>(type: "uuid", nullable: false),
                    monto_moneda = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    monto_valor = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    fecha_pago = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    confirmado = table.Column<bool>(type: "boolean", nullable: false),
                    estado = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    usuario_creacion = table.Column<int>(type: "integer", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    usuario_actualizacion = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pago", x => x.id);
                    table.ForeignKey(
                        name: "FK_pago_cita_cita_id",
                        column: x => x.cita_id,
                        principalSchema: "citasmedicas",
                        principalTable: "cita",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_cita_medico_id",
                schema: "citasmedicas",
                table: "cita",
                column: "medico_id");

            migrationBuilder.CreateIndex(
                name: "IX_cita_paciente_id",
                schema: "citasmedicas",
                table: "cita",
                column: "paciente_id");

            migrationBuilder.CreateIndex(
                name: "IX_horario_atencion_medico_id",
                schema: "citasmedicas",
                table: "horario_atencion",
                column: "medico_id");

            migrationBuilder.CreateIndex(
                name: "IX_medico_especialidad_id",
                schema: "citasmedicas",
                table: "medico",
                column: "especialidad_id");

            migrationBuilder.CreateIndex(
                name: "IX_medico_tipo_documento_numero_documento",
                schema: "citasmedicas",
                table: "medico",
                columns: new[] { "tipo_documento", "numero_documento" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_paciente_celular_codigo_pais_celular_numero",
                schema: "citasmedicas",
                table: "paciente",
                columns: new[] { "celular_codigo_pais", "celular_numero" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_paciente_tipo_documento_numero_documento",
                schema: "citasmedicas",
                table: "paciente",
                columns: new[] { "tipo_documento", "numero_documento" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pago_cita_id",
                schema: "citasmedicas",
                table: "pago",
                column: "cita_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "horario_atencion",
                schema: "citasmedicas");

            migrationBuilder.DropTable(
                name: "pago",
                schema: "citasmedicas");

            migrationBuilder.DropTable(
                name: "cita",
                schema: "citasmedicas");

            migrationBuilder.DropTable(
                name: "medico",
                schema: "citasmedicas");

            migrationBuilder.DropTable(
                name: "paciente",
                schema: "citasmedicas");

            migrationBuilder.DropTable(
                name: "especialidad",
                schema: "citasmedicas");
        }
    }
}
