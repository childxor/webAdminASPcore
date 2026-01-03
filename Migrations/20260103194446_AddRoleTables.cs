using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace lottoly_pound.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sys_role",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    rolename = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    roledisplayname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    isactive = table.Column<bool>(type: "bit", nullable: false),
                    isdeleted = table.Column<bool>(type: "bit", nullable: false),
                    createdby = table.Column<int>(type: "int", nullable: true),
                    createddate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updatedby = table.Column<int>(type: "int", nullable: true),
                    updateddate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    remark = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_role", x => x.id);
                    table.ForeignKey(
                        name: "FK_sys_role_sys_user_createdby",
                        column: x => x.createdby,
                        principalTable: "sys_user",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_sys_role_sys_user_updatedby",
                        column: x => x.updatedby,
                        principalTable: "sys_user",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "sys_role_permission",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    roleid = table.Column<int>(type: "int", nullable: false),
                    permissionid = table.Column<int>(type: "int", nullable: false),
                    isactive = table.Column<bool>(type: "bit", nullable: false),
                    createdby = table.Column<int>(type: "int", nullable: true),
                    createddate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updatedby = table.Column<int>(type: "int", nullable: true),
                    updateddate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    remark = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_role_permission", x => x.id);
                    table.ForeignKey(
                        name: "FK_sys_role_permission_sys_permission_permissionid",
                        column: x => x.permissionid,
                        principalTable: "sys_permission",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sys_role_permission_sys_role_roleid",
                        column: x => x.roleid,
                        principalTable: "sys_role",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sys_role_permission_sys_user_createdby",
                        column: x => x.createdby,
                        principalTable: "sys_user",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_sys_role_permission_sys_user_updatedby",
                        column: x => x.updatedby,
                        principalTable: "sys_user",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "sys_user_role",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    userid = table.Column<int>(type: "int", nullable: false),
                    roleid = table.Column<int>(type: "int", nullable: false),
                    isactive = table.Column<bool>(type: "bit", nullable: false),
                    createdby = table.Column<int>(type: "int", nullable: true),
                    createddate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updatedby = table.Column<int>(type: "int", nullable: true),
                    updateddate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    remark = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_user_role", x => x.id);
                    table.ForeignKey(
                        name: "FK_sys_user_role_sys_role_roleid",
                        column: x => x.roleid,
                        principalTable: "sys_role",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sys_user_role_sys_user_createdby",
                        column: x => x.createdby,
                        principalTable: "sys_user",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_sys_user_role_sys_user_updatedby",
                        column: x => x.updatedby,
                        principalTable: "sys_user",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_sys_user_role_sys_user_userid",
                        column: x => x.userid,
                        principalTable: "sys_user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_sys_role_createdby",
                table: "sys_role",
                column: "createdby");

            migrationBuilder.CreateIndex(
                name: "IX_sys_role_isactive",
                table: "sys_role",
                column: "isactive");

            migrationBuilder.CreateIndex(
                name: "IX_sys_role_isdeleted",
                table: "sys_role",
                column: "isdeleted");

            migrationBuilder.CreateIndex(
                name: "IX_sys_role_rolename",
                table: "sys_role",
                column: "rolename",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sys_role_updatedby",
                table: "sys_role",
                column: "updatedby");

            migrationBuilder.CreateIndex(
                name: "IX_sys_role_permission_createdby",
                table: "sys_role_permission",
                column: "createdby");

            migrationBuilder.CreateIndex(
                name: "IX_sys_role_permission_isactive",
                table: "sys_role_permission",
                column: "isactive");

            migrationBuilder.CreateIndex(
                name: "IX_sys_role_permission_permissionid",
                table: "sys_role_permission",
                column: "permissionid");

            migrationBuilder.CreateIndex(
                name: "IX_sys_role_permission_roleid",
                table: "sys_role_permission",
                column: "roleid");

            migrationBuilder.CreateIndex(
                name: "IX_sys_role_permission_roleid_permissionid",
                table: "sys_role_permission",
                columns: new[] { "roleid", "permissionid" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sys_role_permission_updatedby",
                table: "sys_role_permission",
                column: "updatedby");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_role_createdby",
                table: "sys_user_role",
                column: "createdby");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_role_isactive",
                table: "sys_user_role",
                column: "isactive");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_role_roleid",
                table: "sys_user_role",
                column: "roleid");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_role_updatedby",
                table: "sys_user_role",
                column: "updatedby");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_role_userid",
                table: "sys_user_role",
                column: "userid");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_role_userid_roleid",
                table: "sys_user_role",
                columns: new[] { "userid", "roleid" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sys_role_permission");

            migrationBuilder.DropTable(
                name: "sys_user_role");

            migrationBuilder.DropTable(
                name: "sys_role");
        }
    }
}
