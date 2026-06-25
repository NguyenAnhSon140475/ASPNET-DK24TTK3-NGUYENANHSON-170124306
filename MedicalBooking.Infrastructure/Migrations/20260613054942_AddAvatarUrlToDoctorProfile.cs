using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedicalBooking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAvatarUrlToDoctorProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AvatarUrl",
                table: "DoctorProfiles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvatarUrl",
                table: "DoctorProfiles");
        }
    }
}
