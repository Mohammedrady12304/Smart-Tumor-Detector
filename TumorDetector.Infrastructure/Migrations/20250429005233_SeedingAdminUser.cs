using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TumorDetector.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedingAdminUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO [security].[Users] ([Id], [FirstName], [LastName], [Code], [YearsOfExperiences], [DetectoinImage], [DoctorHasClinic], [ClinicId], [MobilePhone], [BirthOfDate], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount], [ProfilePicture]) VALUES (N'bdcda6b2-c0ec-496a-a8c7-ba69203b2a38', N'', N'', N'', NULL, N'', 0, NULL, N'01208764313', N'2002-01-24', N'Admin', N'ADMIN', N'Admin@test.com', N'ADMIN@TEST.COM', 0, N'AQAAAAIAAYagAAAAEDfkLbkesNHv/ebMj4EPK+A1ay2jE/feYsLb/KEhdAixoeC1HAS5EifM/cKIJb8yqw==', N'P3RG2OPCRZASN42WUH62UWMRQ5OAZPUW', N'a1826d43-17b2-4b3a-9f43-ccbeb6c306d6', NULL, 0, 0, NULL, 1, 0, 0x89504E470D0A1A0A0000000D494844520000011E00000119080600000041CC4A6E000000017352474200AECE1CE90000000467414D410000B18F0BFC6105000000097048597300000EC300000EC301C76FA8640000293549444154785EED9DF7B31C35D686C75E70CE01671CC03660B3C05651FCFFBF52CB069B9CA373C036F6)");
            migrationBuilder.Sql("INSERT INTO [security].[UserRoles] ([UserId],[RoleId]) select 'bdcda6b2-c0ec-496a-a8c7-ba69203b2a38' , Id from [security].[Roles]");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("delete from [security].[Users] where id = 'bdcda6b2-c0ec-496a-a8c7-ba69203b2a38'");
            migrationBuilder.Sql("delete from [security].[UserRoles] where UserId = 'bdcda6b2-c0ec-496a-a8c7-ba69203b2a38'");

        }
    }
}
