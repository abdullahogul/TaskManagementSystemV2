using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskManagementSystemV2.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Surname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RejectReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignedDepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tasks_Departments_AssignedDepartmentId",
                        column: x => x.AssignedDepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Tasks_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("60bece64-d9fe-4533-a326-08569eaa37df"), "Human Resources" },
                    { new Guid("927759d0-61d9-49e9-9f04-48536964b6c9"), "Sales" },
                    { new Guid("fd9e1927-baaa-4d65-8380-f7b0cb35beed"), "Marketing" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "DepartmentId", "Email", "Name", "Password", "Role", "Surname", "Title" },
                values: new object[,]
                {
                    { new Guid("53e9054e-7028-4efc-ad10-4fc21da7a7c8"), new Guid("60bece64-d9fe-4533-a326-08569eaa37df"), "joe@company.com", "Joe", "joe1234!", "Employee", "Bloggs", "Human Resources Specialist" },
                    { new Guid("69bdc567-73b3-425d-a0e3-ca5243435da1"), new Guid("fd9e1927-baaa-4d65-8380-f7b0cb35beed"), "jan@company.com", "Jan", "jan1234!", "Manager", "Kowalski", "Marketing Department Manager" },
                    { new Guid("6ad6fc80-aedc-453f-86f6-ae1daee3bdd2"), new Guid("fd9e1927-baaa-4d65-8380-f7b0cb35beed"), "arda@company.com", "Arda", "arda1234!", "Employee", "Turan", "Marketing Specialist" },
                    { new Guid("702a82ba-02ca-4ab8-82d1-94f501e535e0"), new Guid("927759d0-61d9-49e9-9f04-48536964b6c9"), "jean@company.com", "Jean", "jean1234!", "Employee", "Dupont", "Sales Specialist" },
                    { new Guid("86dfdcd5-bd0e-4d0c-b754-7d36055761cb"), new Guid("927759d0-61d9-49e9-9f04-48536964b6c9"), "john@company.com", "John", "john1234!", "Manager", "Doe", "Sales Department Manager" },
                    { new Guid("954f60ae-b788-4bc2-b2a1-45abb9a8e6fd"), new Guid("60bece64-d9fe-4533-a326-08569eaa37df"), "mary@company.com", "Mery", "mary1234!", "Manager", "Glenn", "Human Resources Manager" },
                    { new Guid("b2a90398-fbb9-42c5-8831-b838c3948f86"), new Guid("927759d0-61d9-49e9-9f04-48536964b6c9"), "max@company.com", "Max", "max1234!", "Employee", "Mustermann", "Sales Specialist" },
                    { new Guid("e21dbfee-6bc8-44fc-b921-5a703cb0ba84"), new Guid("fd9e1927-baaa-4d65-8380-f7b0cb35beed"), "ahmet@company.com", "Ahmet", "ahmet1234!", "Employee", "Mehmet", "Marketing Specialist" },
                    { new Guid("fbe707f5-4ded-46e9-8f96-499efc03425b"), new Guid("60bece64-d9fe-4533-a326-08569eaa37df"), "jane@company.com", "Jane", "jane1234!", "Employee", "Doe", "Human Resources Specialist" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_AssignedDepartmentId",
                table: "Tasks",
                column: "AssignedDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_CreatedByUserId",
                table: "Tasks",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_DepartmentId",
                table: "Users",
                column: "DepartmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tasks");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
