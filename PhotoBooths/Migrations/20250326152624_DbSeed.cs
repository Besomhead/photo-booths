using Microsoft.EntityFrameworkCore.Migrations;
using PhotoBooths.Enum;
using System.Text.Json;

#nullable disable

namespace PhotoBooths.Migrations
{
    /// <inheritdoc />
    public partial class DbSeed : Migration
    {
        private const int WorkFactor = 12;

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "users",
                columns: ["first_name", "last_name", "email", "password", "phone_number", "address", "roles"],
                values: new object[,]
                {
                    { "Alice", "Test", "alice@example.com", BCrypt.Net.BCrypt.HashPassword("test123", WorkFactor), "+123456789", "Test Drive, 1-2", JsonSerializer.Serialize(new List<RoleName>{ RoleName.ADMINISTRATOR }) },
                    { "Bob", "Test", "bob@example.com", BCrypt.Net.BCrypt.HashPassword("test123", WorkFactor), "+123456789", "Test Drive, 1-2", JsonSerializer.Serialize(new List<RoleName>{ RoleName.ADMINISTRATOR }) },
                    { "Candy", "Test", "candy@example.com", BCrypt.Net.BCrypt.HashPassword("test123", WorkFactor), "+123456789", "Test Drive, 1-2", JsonSerializer.Serialize(new List<RoleName>{ RoleName.CUSTOMER }) },
                    { "Duke", "Test", "duke@example.com", BCrypt.Net.BCrypt.HashPassword("test123", WorkFactor), "+123456789", "Test Drive, 1-2", JsonSerializer.Serialize(new List<RoleName>{ RoleName.CUSTOMER }) },
                    { "Eve", "Test", "eve@example.com", BCrypt.Net.BCrypt.HashPassword("test123", WorkFactor), "+123456789", "Test Drive, 1-2", JsonSerializer.Serialize(new List<RoleName>{ RoleName.CUSTOMER, RoleName.ADMINISTRATOR }) }
                }
            );

            migrationBuilder.InsertData(
                table: "locations",
                columns: ["name", "address", "city", "state", "zip_code"],
                values: new object[,]
                {
                    { "Test Location 1", "Test Drive, 1-2", "Testville", "TT", "90000" },
                    { "Test Location 2", "Test Drive, 2-2", "Testville", "TT", "90000" },
                    { "Test Location 3", "Test Drive, 3-2", "Testville", "TT", "90000" },
                    { "Test Location 4", "Test Drive, 4-2", "Testville", "TT", "90000" },
                    { "Test Location 5", "Test Drive, 5-2", "Testville", "TT", "90000" }
                }
            );

            migrationBuilder.InsertData(
                table: "photo_booths",
                columns: ["name", "type", "description", "hourly_rate", "availability_status", "location_id"],
                values: new object[,]
                {
                    { "Test Booth 1", PhotoBoothType.ENCLOSED.ToString(), "Test Booth", 1.5, PhotoBoothAvailability.AVAILABLE.ToString(), 1 },
                    { "Test Booth 2", PhotoBoothType.MIRROR_BOOTH.ToString(), "Test Booth", 1.5, PhotoBoothAvailability.AVAILABLE.ToString(), 2 },
                    { "Test Booth 3", PhotoBoothType.ENCLOSED.ToString(), "Test Booth", 1.5, PhotoBoothAvailability.MAINTENANCE.ToString(), 2 },
                    { "Test Booth 4", PhotoBoothType.OPEN_AIR.ToString(), "Test Booth", 1.5, PhotoBoothAvailability.AVAILABLE.ToString(), 3 },
                    { "Test Booth 5", PhotoBoothType.MIRROR_BOOTH.ToString(), "Test Booth", 1.5, PhotoBoothAvailability.UNAVAILABLE.ToString(), 5 }
                }
            );

            migrationBuilder.InsertData(
                table: "bookings",
                columns: ["start_date_time", "end_date_time", "total_cost", "status", "user_id", "booth_id"],
                values: new object[,]
                {
                    { DateTime.Now, DateTime.Now, 20, BookingStatus.CONFIRMED.ToString(), 1, 1 },
                    { DateTime.Now, DateTime.Now, 120, BookingStatus.CANCELLED.ToString(), 1, 2 },
                    { DateTime.Now, DateTime.Now, 75, BookingStatus.CONFIRMED.ToString(), 1, 3 },
                    { DateTime.Now, DateTime.Now, 52, BookingStatus.PENDING.ToString(), 2, 1 },
                    { DateTime.Now, DateTime.Now, 23, BookingStatus.CANCELLED.ToString(), 2, 2 },
                    { DateTime.Now, DateTime.Now, 20, BookingStatus.PENDING.ToString(), 3, 1 },
                    { DateTime.Now, DateTime.Now, 60, BookingStatus.CONFIRMED.ToString(), 4, 1 },
                    { DateTime.Now, DateTime.Now, 20, BookingStatus.PENDING.ToString(), 4, 4 },
                    { DateTime.Now, DateTime.Now, 40, BookingStatus.CANCELLED.ToString(), 4, 5 },
                    { DateTime.Now, DateTime.Now, 20, BookingStatus.CANCELLED.ToString(), 4, 2 }
                }
            );

            migrationBuilder.InsertData(
                table: "booth_reviews",
                columns: ["rating", "comment", "review_date", "user_id", "booth_id"],
                values: new object[,]
                {
                    { 5, "No comments.", DateTime.Now, 1, 1 },
                    { 2, "No comments.", DateTime.Now, 1, 2 },
                    { 3, "No comments.", DateTime.Now, 1, 3 },
                    { 4, "No comments.", DateTime.Now, 1, 4 },
                    { 1, "No comments.", DateTime.Now, 2, 2 },
                    { 5, "No comments.", DateTime.Now, 2, 4 },
                    { 5, "No comments.", DateTime.Now, 3, 5 },
                    { 5, "No comments.", DateTime.Now, 3, 3 },
                    { 4, "No comments.", DateTime.Now, 4, 4 },
                    { 2, "No comments.", DateTime.Now, 5, 5 }
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM users", true);
            migrationBuilder.Sql("DELETE FROM photo_booths", true);
            migrationBuilder.Sql("DELETE FROM locations", true);
            migrationBuilder.Sql("DELETE FROM bookings", true);
            migrationBuilder.Sql("DELETE FROM booth_reviews", true);
        }
    }
}