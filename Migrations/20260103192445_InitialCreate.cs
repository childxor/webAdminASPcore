using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace lottoly_pound.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sys_module",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    modulename = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    moduledisplayname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    moduleicon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    moduleurl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    displayorder = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_sys_module", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sys_user",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    username = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    fullname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    isactive = table.Column<bool>(type: "bit", nullable: false),
                    isdeleted = table.Column<bool>(type: "bit", nullable: false),
                    lastlogindate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    lastloginip = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    createdby = table.Column<int>(type: "int", nullable: true),
                    createddate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updatedby = table.Column<int>(type: "int", nullable: true),
                    updateddate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    remark = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_user", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sys_child_module",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    moduleid = table.Column<int>(type: "int", nullable: false),
                    childmodulename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    childmoduledisplayname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    childmoduleicon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    childmoduleurl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    displayorder = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_sys_child_module", x => x.id);
                    table.ForeignKey(
                        name: "FK_sys_child_module_sys_module_moduleid",
                        column: x => x.moduleid,
                        principalTable: "sys_module",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "sys_audit_log",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    userid = table.Column<int>(type: "int", nullable: true),
                    username = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    actiontype = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    tablename = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    recordid = table.Column<int>(type: "int", nullable: true),
                    oldvalues = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    newvalues = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ipaddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    useragent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    errormessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    logdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    remark = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_audit_log", x => x.id);
                    table.ForeignKey(
                        name: "FK_sys_audit_log_sys_user_userid",
                        column: x => x.userid,
                        principalTable: "sys_user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "sys_login_log",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    userid = table.Column<int>(type: "int", nullable: true),
                    username = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ipaddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    useragent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    logintype = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    errormessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    logdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    remark = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_login_log", x => x.id);
                    table.ForeignKey(
                        name: "FK_sys_login_log_sys_user_userid",
                        column: x => x.userid,
                        principalTable: "sys_user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "sys_session",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    userid = table.Column<int>(type: "int", nullable: false),
                    sessiontoken = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ipaddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    useragent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    logindate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    logoutdate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    expirydate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isactive = table.Column<bool>(type: "bit", nullable: false),
                    remark = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_session", x => x.id);
                    table.ForeignKey(
                        name: "FK_sys_session_sys_user_userid",
                        column: x => x.userid,
                        principalTable: "sys_user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "sys_permission",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    moduleid = table.Column<int>(type: "int", nullable: true),
                    childmoduleid = table.Column<int>(type: "int", nullable: true),
                    permissionname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    permissiondisplayname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    permissiontype = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    permissioncode = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_sys_permission", x => x.id);
                    table.ForeignKey(
                        name: "FK_sys_permission_sys_child_module_childmoduleid",
                        column: x => x.childmoduleid,
                        principalTable: "sys_child_module",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_sys_permission_sys_module_moduleid",
                        column: x => x.moduleid,
                        principalTable: "sys_module",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "sys_user_permission",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    userid = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_sys_user_permission", x => x.id);
                    table.ForeignKey(
                        name: "FK_sys_user_permission_sys_permission_permissionid",
                        column: x => x.permissionid,
                        principalTable: "sys_permission",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sys_user_permission_sys_user_userid",
                        column: x => x.userid,
                        principalTable: "sys_user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_sys_audit_log_actiontype",
                table: "sys_audit_log",
                column: "actiontype");

            migrationBuilder.CreateIndex(
                name: "IX_sys_audit_log_logdate",
                table: "sys_audit_log",
                column: "logdate");

            migrationBuilder.CreateIndex(
                name: "IX_sys_audit_log_tablename",
                table: "sys_audit_log",
                column: "tablename");

            migrationBuilder.CreateIndex(
                name: "IX_sys_audit_log_userid",
                table: "sys_audit_log",
                column: "userid");

            migrationBuilder.CreateIndex(
                name: "IX_sys_audit_log_username",
                table: "sys_audit_log",
                column: "username");

            migrationBuilder.CreateIndex(
                name: "IX_sys_child_module_displayorder",
                table: "sys_child_module",
                column: "displayorder");

            migrationBuilder.CreateIndex(
                name: "IX_sys_child_module_isactive",
                table: "sys_child_module",
                column: "isactive");

            migrationBuilder.CreateIndex(
                name: "IX_sys_child_module_isdeleted",
                table: "sys_child_module",
                column: "isdeleted");

            migrationBuilder.CreateIndex(
                name: "IX_sys_child_module_moduleid",
                table: "sys_child_module",
                column: "moduleid");

            migrationBuilder.CreateIndex(
                name: "IX_sys_login_log_logdate",
                table: "sys_login_log",
                column: "logdate");

            migrationBuilder.CreateIndex(
                name: "IX_sys_login_log_logintype",
                table: "sys_login_log",
                column: "logintype");

            migrationBuilder.CreateIndex(
                name: "IX_sys_login_log_userid",
                table: "sys_login_log",
                column: "userid");

            migrationBuilder.CreateIndex(
                name: "IX_sys_login_log_username",
                table: "sys_login_log",
                column: "username");

            migrationBuilder.CreateIndex(
                name: "IX_sys_module_displayorder",
                table: "sys_module",
                column: "displayorder");

            migrationBuilder.CreateIndex(
                name: "IX_sys_module_isactive",
                table: "sys_module",
                column: "isactive");

            migrationBuilder.CreateIndex(
                name: "IX_sys_module_isdeleted",
                table: "sys_module",
                column: "isdeleted");

            migrationBuilder.CreateIndex(
                name: "IX_sys_module_modulename",
                table: "sys_module",
                column: "modulename",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sys_permission_childmoduleid",
                table: "sys_permission",
                column: "childmoduleid");

            migrationBuilder.CreateIndex(
                name: "IX_sys_permission_isactive",
                table: "sys_permission",
                column: "isactive");

            migrationBuilder.CreateIndex(
                name: "IX_sys_permission_isdeleted",
                table: "sys_permission",
                column: "isdeleted");

            migrationBuilder.CreateIndex(
                name: "IX_sys_permission_moduleid",
                table: "sys_permission",
                column: "moduleid");

            migrationBuilder.CreateIndex(
                name: "IX_sys_permission_permissiontype",
                table: "sys_permission",
                column: "permissiontype");

            migrationBuilder.CreateIndex(
                name: "IX_sys_session_expirydate",
                table: "sys_session",
                column: "expirydate");

            migrationBuilder.CreateIndex(
                name: "IX_sys_session_isactive",
                table: "sys_session",
                column: "isactive");

            migrationBuilder.CreateIndex(
                name: "IX_sys_session_sessiontoken",
                table: "sys_session",
                column: "sessiontoken",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sys_session_userid",
                table: "sys_session",
                column: "userid");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_isactive",
                table: "sys_user",
                column: "isactive");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_isdeleted",
                table: "sys_user",
                column: "isdeleted");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_username",
                table: "sys_user",
                column: "username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_permission_isactive",
                table: "sys_user_permission",
                column: "isactive");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_permission_permissionid",
                table: "sys_user_permission",
                column: "permissionid");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_permission_userid",
                table: "sys_user_permission",
                column: "userid");

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_permission_userid_permissionid",
                table: "sys_user_permission",
                columns: new[] { "userid", "permissionid" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sys_audit_log");

            migrationBuilder.DropTable(
                name: "sys_login_log");

            migrationBuilder.DropTable(
                name: "sys_session");

            migrationBuilder.DropTable(
                name: "sys_user_permission");

            migrationBuilder.DropTable(
                name: "sys_permission");

            migrationBuilder.DropTable(
                name: "sys_user");

            migrationBuilder.DropTable(
                name: "sys_child_module");

            migrationBuilder.DropTable(
                name: "sys_module");
        }
    }
}
