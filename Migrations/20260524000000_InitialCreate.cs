using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlwaysPet.Api.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "T_AP_CLINICA",
                columns: table => new
                {
                    ID_CLINICA = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    NM_CLINICA = table.Column<string>(type: "NVARCHAR2(120)", maxLength: 120, nullable: false),
                    DS_CIDADE = table.Column<string>(type: "NVARCHAR2(80)", maxLength: 80, nullable: false),
                    DS_ESPECIALIDADE = table.Column<string>(type: "NVARCHAR2(80)", maxLength: 80, nullable: false),
                    NR_TELEFONE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AP_CLINICA", x => x.ID_CLINICA);
                });

            migrationBuilder.CreateTable(
                name: "T_AP_TUTOR",
                columns: table => new
                {
                    ID_TUTOR = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    NM_TUTOR = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    DS_EMAIL = table.Column<string>(type: "NVARCHAR2(120)", maxLength: 120, nullable: false),
                    NR_TELEFONE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false),
                    DT_CADASTRO = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AP_TUTOR", x => x.ID_TUTOR);
                });

            migrationBuilder.CreateTable(
                name: "T_AP_PET",
                columns: table => new
                {
                    ID_PET = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    ID_TUTOR = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    NM_PET = table.Column<string>(type: "NVARCHAR2(80)", maxLength: 80, nullable: false),
                    DS_ESPECIE = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    DS_RACA = table.Column<string>(type: "NVARCHAR2(80)", maxLength: 80, nullable: true),
                    NR_IDADE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    DS_STATUS = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AP_PET", x => x.ID_PET);
                    table.ForeignKey(
                        name: "FK_T_AP_PET_T_AP_TUTOR_ID_TUTOR",
                        column: x => x.ID_TUTOR,
                        principalTable: "T_AP_TUTOR",
                        principalColumn: "ID_TUTOR",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "T_AP_CONSULTA",
                columns: table => new
                {
                    ID_CONSULTA = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    ID_PET = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ID_CLINICA = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    DT_CONSULTA = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    DS_TIPO = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    VL_CONSULTA = table.Column<decimal>(type: "DECIMAL(18, 2)", nullable: false),
                    DS_OBSERVACAO = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AP_CONSULTA", x => x.ID_CONSULTA);
                    table.ForeignKey(
                        name: "FK_T_AP_CONSULTA_T_AP_CLINICA_ID_CLINICA",
                        column: x => x.ID_CLINICA,
                        principalTable: "T_AP_CLINICA",
                        principalColumn: "ID_CLINICA",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_T_AP_CONSULTA_T_AP_PET_ID_PET",
                        column: x => x.ID_PET,
                        principalTable: "T_AP_PET",
                        principalColumn: "ID_PET",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(name: "IX_T_AP_CONSULTA_ID_CLINICA", table: "T_AP_CONSULTA", column: "ID_CLINICA");
            migrationBuilder.CreateIndex(name: "IX_T_AP_CONSULTA_ID_PET", table: "T_AP_CONSULTA", column: "ID_PET");
            migrationBuilder.CreateIndex(name: "IX_T_AP_PET_ID_TUTOR", table: "T_AP_PET", column: "ID_TUTOR");
            migrationBuilder.CreateIndex(name: "IX_T_AP_TUTOR_DS_EMAIL", table: "T_AP_TUTOR", column: "DS_EMAIL", unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "T_AP_CONSULTA");
            migrationBuilder.DropTable(name: "T_AP_CLINICA");
            migrationBuilder.DropTable(name: "T_AP_PET");
            migrationBuilder.DropTable(name: "T_AP_TUTOR");
        }
    }
}
