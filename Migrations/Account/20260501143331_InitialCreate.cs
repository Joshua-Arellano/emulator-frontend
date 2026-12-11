using Microsoft.EntityFrameworkCore.Migrations;

namespace FinalProject.Migrations.Account
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Accounts",
                columns: table => new
                {
                    AccountID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountUsername = table.Column<string>(nullable: true),
                    AccountPassword = table.Column<string>(nullable: true),
                    AccountEmail = table.Column<string>(nullable: true),
                    AccountEmuFolderPath = table.Column<string>(nullable: true),
                    AccountSystemRomPath = table.Column<string>(nullable: true),
                    AccountSystemManualPath = table.Column<string>(nullable: true),
                    AccountIsAdmin = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.AccountID);
                });

            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "AccountID", "AccountEmail", "AccountEmuFolderPath", "AccountIsAdmin", "AccountPassword", "AccountSystemManualPath", "AccountSystemRomPath", "AccountUsername" },
                values: new object[] { 1, "admin@reddspalace.com", "C:\\Apps\\Mesen_2.1.1_Windows", true, "$2b$10$yaEfQw5DAyKqQsu/qrg1fOp.U1F20gi688NxenuO9aFZ1a5sT1IE6", "F:\\Roms\\Nintendo\\nes\\manuals", "E:\\Roms\\Nintendo\\nes", "admin" });

            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "AccountID", "AccountEmail", "AccountEmuFolderPath", "AccountIsAdmin", "AccountPassword", "AccountSystemManualPath", "AccountSystemRomPath", "AccountUsername" },
                values: new object[] { 2, "user@reddspalace.com", "C:\\Apps\\Mesen_2.1.1_Windows", false, "$2b$10$2tBKNaYcyomaS1Io62c6QeopNasyfnbD71Hxd/YiVEcegD0.JlLMK", "F:\\Roms\\Nintendo\\nes\\manuals", "E:\\Roms\\Nintendo\\nes", "user" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Accounts");
        }
    }
}
