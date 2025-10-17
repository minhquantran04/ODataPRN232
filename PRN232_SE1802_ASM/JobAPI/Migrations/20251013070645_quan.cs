using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobAPI.Migrations
{
    /// <inheritdoc />
    public partial class quan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Job",
                table: "Job");

            migrationBuilder.RenameTable(
                name: "Job",
                newName: "Jobs");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Jobs",
                table: "Jobs",
                column: "Id");

            migrationBuilder.InsertData(
                table: "Jobs",
                columns: new[] { "Id", "Company", "CreatedAt", "Description", "Experience", "Location", "Salary", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "FPT Software", new DateTime(2025, 9, 23, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8269), "Develop backend services using .NET Core", 2, "Ho Chi Minh", 1500m, "Backend Developer", null },
                    { 2, "VNG Corporation", new DateTime(2025, 9, 24, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8627), "Build UI with ReactJS", 1, "Ho Chi Minh", 1400m, "Frontend Developer", null },
                    { 3, "Viettel", new DateTime(2025, 9, 25, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8632), "Full stack development with .NET and React", 3, "Ha Noi", 2000m, "Full Stack Developer", null },
                    { 4, "Grab Vietnam", new DateTime(2025, 9, 26, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8634), "Manage CI/CD pipelines", 4, "Ho Chi Minh", 2200m, "DevOps Engineer", null },
                    { 5, "Shopee", new DateTime(2025, 9, 27, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8636), "Build data pipelines", 2, "Ho Chi Minh", 1800m, "Data Engineer", null },
                    { 6, "Tiki", new DateTime(2025, 9, 28, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8638), "Develop mobile apps with Flutter", 2, "Ha Noi", 1600m, "Mobile Developer", null },
                    { 7, "Sendo", new DateTime(2025, 9, 29, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8640), "Test automation", 1, "Da Nang", 1200m, "QA Engineer", null },
                    { 8, "MISA", new DateTime(2025, 9, 30, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8663), "Analyze system requirements", 3, "Ha Noi", 1700m, "System Analyst", null },
                    { 9, "Nash Tech", new DateTime(2025, 10, 1, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8665), "Lead technical team", 5, "Ho Chi Minh", 3000m, "Technical Lead", null },
                    { 10, "Lazada", new DateTime(2025, 10, 2, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8667), "Manage product development", 4, "Ho Chi Minh", 2500m, "Product Manager", null },
                    { 11, "FPT", new DateTime(2025, 10, 3, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8669), "Analyze business processes", 2, "Ha Noi", 1500m, "Business Analyst", null },
                    { 12, "Gapo", new DateTime(2025, 10, 4, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8672), "Design user interfaces", 2, "Ho Chi Minh", 1300m, "UX/UI Designer", null },
                    { 13, "Vietcombank", new DateTime(2025, 10, 5, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8674), "Implement security measures", 4, "Ha Noi", 2400m, "Security Engineer", null },
                    { 14, "VinAI", new DateTime(2025, 10, 6, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8675), "Build ML models", 3, "Ha Noi", 2800m, "Machine Learning Engineer", null },
                    { 15, "CMC", new DateTime(2025, 10, 7, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8677), "Design cloud infrastructure", 6, "Da Nang", 3200m, "Cloud Architect", null },
                    { 16, "TMA Solutions", new DateTime(2025, 10, 8, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8679), "Manage databases", 3, "Ho Chi Minh", 1600m, "Database Administrator", null },
                    { 17, "KMS Technology", new DateTime(2025, 10, 9, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8681), "Facilitate Agile teams", 4, "Ho Chi Minh", 2100m, "Scrum Master", null },
                    { 18, "Viettel", new DateTime(2025, 10, 10, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8683), "Design network infrastructure", 2, "Ha Noi", 1500m, "Network Engineer", null },
                    { 19, "Coin98", new DateTime(2025, 10, 11, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8685), "Develop blockchain solutions", 3, "Ho Chi Minh", 2600m, "Blockchain Developer", null },
                    { 20, "VinBigData", new DateTime(2025, 10, 12, 14, 6, 43, 209, DateTimeKind.Local).AddTicks(8686), "Develop AI applications", 4, "Ha Noi", 2900m, "AI Engineer", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Jobs",
                table: "Jobs");

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.RenameTable(
                name: "Jobs",
                newName: "Job");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Job",
                table: "Job",
                column: "Id");
        }
    }
}
