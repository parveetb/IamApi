using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IAM.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccountStatusType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "varchar(45)", maxLength: 45, nullable: false),
                    ModifiedTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountStatusType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Application",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false),
                    ExternalId = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false),
                    ProvisioningServiceName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    ModifiedTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Application", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Member",
                columns: table => new
                {
                    CustomerNumber = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "Date", nullable: true),
                    NINumber = table.Column<string>(type: "varchar(9)", maxLength: 9, nullable: true),
                    Postcode = table.Column<string>(type: "varchar(25)", maxLength: 25, nullable: true),
                    ModifiedTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Member", x => x.CustomerNumber);
                });

            migrationBuilder.CreateTable(
                name: "ConsentVersion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicationId = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    ActivationDate = table.Column<DateTime>(type: "Date", nullable: false),
                    ModifiedTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsentVersion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsentVersion_Application_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "Application",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerNumber = table.Column<int>(type: "int", nullable: false),
                    IdpObjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(75)", maxLength: 75, nullable: false),
                    AuthenticationPhoneNumber = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    AccountStatusTypeId = table.Column<int>(type: "int", nullable: false),
                    ModifiedTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                    table.ForeignKey(
                        name: "FK_User_AccountStatusType_AccountStatusTypeId",
                        column: x => x.AccountStatusTypeId,
                        principalTable: "AccountStatusType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_User_Member_CustomerNumber",
                        column: x => x.CustomerNumber,
                        principalTable: "Member",
                        principalColumn: "CustomerNumber",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserConsent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ConsentVersionId = table.Column<int>(type: "int", nullable: false),
                    ModifiedTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserConsent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserConsent_ConsentVersion_ConsentVersionId",
                        column: x => x.ConsentVersionId,
                        principalTable: "ConsentVersion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserConsent_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserUniqueIdentifier",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ApplicationId = table.Column<int>(type: "int", nullable: false),
                    ModifiedTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserUniqueIdentifier", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserUniqueIdentifier_Application_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "Application",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserUniqueIdentifier_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AccountStatusType",
                columns: new[] { "Id", "CreatedTimestamp", "Description", "ModifiedTimestamp" },
                values: new object[,]
                {
                    { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Inactive", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Suspended", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Application_Name",
                table: "Application",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConsentVersion_ApplicationId",
                table: "ConsentVersion",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_Member_NINumber",
                table: "Member",
                column: "NINumber",
                unique: true,
                filter: "[NINumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_User_AccountStatusTypeId",
                table: "User",
                column: "AccountStatusTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_User_CustomerNumber",
                table: "User",
                column: "CustomerNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_Email",
                table: "User",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_IdpObjectId",
                table: "User",
                column: "IdpObjectId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserConsent_ConsentVersionId",
                table: "UserConsent",
                column: "ConsentVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserConsent_UserId",
                table: "UserConsent",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserUniqueIdentifier_ApplicationId",
                table: "UserUniqueIdentifier",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_UserUniqueIdentifier_UserId",
                table: "UserUniqueIdentifier",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserConsent");

            migrationBuilder.DropTable(
                name: "UserUniqueIdentifier");

            migrationBuilder.DropTable(
                name: "ConsentVersion");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "Application");

            migrationBuilder.DropTable(
                name: "AccountStatusType");

            migrationBuilder.DropTable(
                name: "Member");
        }
    }
}
