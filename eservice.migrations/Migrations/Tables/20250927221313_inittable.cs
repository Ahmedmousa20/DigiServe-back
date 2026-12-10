using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class inittable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: "Master");

        migrationBuilder.EnsureSchema(name: "Lookup");

        migrationBuilder.EnsureSchema(name: "Setting");

        migrationBuilder.EnsureSchema(name: "Login");

        migrationBuilder.CreateTable(
            name: "AspNetRoles",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                RoleName = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: true
                ),
                RoleNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                RoleKey = table.Column<int>(type: "int", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: true),
                LastUpdateUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(
                    type: "nvarchar(256)",
                    maxLength: 256,
                    nullable: true
                ),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoles", x => x.Id);
            }
        );

        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                UserName = table.Column<string>(
                    type: "nvarchar(256)",
                    maxLength: 256,
                    nullable: true
                ),
                NormalizedUserName = table.Column<string>(
                    type: "nvarchar(256)",
                    maxLength: 256,
                    nullable: true
                ),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(
                    type: "nvarchar(256)",
                    maxLength: 256,
                    nullable: true
                ),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                AccessFailedCount = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUsers", x => x.Id);
            }
        );

        migrationBuilder.CreateTable(
            name: "Rate",
            schema: "Master",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RateNumber = table.Column<int>(type: "int", nullable: false),
                Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Rate", x => x.Id);
            }
        );

        migrationBuilder.CreateTable(
            name: "Subscribe",
            schema: "Master",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "varbinary(max)",
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Subscribe", x => x.Id);
            }
        );

        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AspNetUserAuditing",
            columns: table => new
            {
                AuditId = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                CreationUserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RoleId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                UserUpdateVersion = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserAuditing", x => x.AuditId);
                table.ForeignKey(
                    name: "FK_AspNetUserAuditing_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AspNetUserLoginHistory",
            columns: table => new
            {
                LoginHistoryId = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                LoginDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LogoutDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                IPAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Success = table.Column<bool>(type: "bit", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserLoginHistory", x => x.LoginHistoryId);
                table.ForeignKey(
                    name: "FK_AspNetUserLoginHistory_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey(
                    "PK_AspNetUserLogins",
                    x => new { x.LoginProvider, x.ProviderKey }
                );
                table.ForeignKey(
                    name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AspNetUserOtpHistory",
            columns: table => new
            {
                OtpId = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Otp = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RequestedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                Used = table.Column<bool>(type: "bit", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserOtpHistory", x => x.OtpId);
                table.ForeignKey(
                    name: "FK_AspNetUserOtpHistory_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AspNetUserSecurity",
            columns: table => new
            {
                SecurityId = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                LastChangedPassword = table.Column<DateTime>(type: "datetime2", nullable: true),
                IPAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastLoginDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastLogoutDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                ForgetPasswordDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                ForgetPasswordCount = table.Column<int>(type: "int", nullable: false),
                Otp = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastOtpDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserSecurity", x => x.SecurityId);
                table.ForeignKey(
                    name: "FK_AspNetUserSecurity_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey(
                    "PK_AspNetUserTokens",
                    x => new
                    {
                        x.UserId,
                        x.LoginProvider,
                        x.Name,
                    }
                );
                table.ForeignKey(
                    name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "AboutUs",
            schema: "Master",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Address = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: false
                ),
                AddressAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Descreption = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DescreptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AboutUs", x => x.Id);
            }
        );

        migrationBuilder.CreateTable(
            name: "AspNetUserProfiles",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FullName = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: true
                ),
                FullNameAr = table.Column<string>(
                    type: "nvarchar(600)",
                    maxLength: 600,
                    nullable: false
                ),
                FirstName = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: true
                ),
                FirstNameAr = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: false
                ),
                MiddleName = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: true
                ),
                MiddleNameAr = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: true
                ),
                LastName = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: true
                ),
                LastNameAr = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: false
                ),
                NationalId = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: false
                ),
                PassportNumber = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: true
                ),
                Address = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: true
                ),
                Email = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: false
                ),
                PhoneNumber = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: false
                ),
                Phone = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                JobTitle = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: true
                ),
                JobTitleAr = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: true
                ),
                ManagementName = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: true
                ),
                CommissionName = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: true
                ),
                FkGenderId = table.Column<int>(type: "int", nullable: true),
                FkUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                IsSecret = table.Column<bool>(type: "bit", nullable: false),
                ProfilePhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                FkCityId = table.Column<int>(type: "int", nullable: true),
                IsEventLeader = table.Column<bool>(type: "bit", nullable: true),
                IsVacation = table.Column<bool>(type: "bit", nullable: false),
                CanPrint = table.Column<bool>(type: "bit", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: true),
                IsPhoneVerified = table.Column<bool>(type: "bit", nullable: false),
                IsEmailVerified = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserProfiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUserProfiles_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AspNetUserProfiles_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AspNetUserProfiles_AspNetUsers_FkUserId",
                    column: x => x.FkUserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "Country",
            schema: "Lookup",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CountryKey = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: true
                ),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Country", x => x.Id);
                table.ForeignKey(
                    name: "FK_Country_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Country_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "DefaultAction",
            schema: "Lookup",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Hint = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DefaultAction", x => x.Id);
                table.ForeignKey(
                    name: "FK_DefaultAction_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_DefaultAction_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "EnumMain",
            schema: "Setting",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                NameAr = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: false
                ),
                Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EnumMain", x => x.Id);
                table.ForeignKey(
                    name: "FK_EnumMain_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_EnumMain_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "EventType",
            schema: "Lookup",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EventTypeE = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: false
                ),
                EventTypeAr = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: false
                ),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EventType", x => x.Id);
                table.ForeignKey(
                    name: "FK_EventType_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_EventType_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "Faq",
            schema: "Master",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FaqQuestion = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: false
                ),
                FaqQuestionAr = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: false
                ),
                FaqAnswer = table.Column<string>(
                    type: "nvarchar(4000)",
                    maxLength: 4000,
                    nullable: false
                ),
                FaqAnswerAr = table.Column<string>(
                    type: "nvarchar(4000)",
                    maxLength: 4000,
                    nullable: false
                ),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Faq", x => x.Id);
                table.ForeignKey(
                    name: "FK_Faq_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Faq_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "MessageType",
            schema: "Lookup",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MessageCode = table.Column<string>(
                    type: "nvarchar(20)",
                    maxLength: 20,
                    nullable: false
                ),
                MessageTypeE = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: false
                ),
                MessageTypeAr = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: false
                ),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MessageType", x => x.Id);
                table.ForeignKey(
                    name: "FK_MessageType_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_MessageType_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "Nationality",
            schema: "Lookup",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Nationality", x => x.Id);
                table.ForeignKey(
                    name: "FK_Nationality_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Nationality_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "PrivacyPolicy",
            schema: "Master",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Address = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: false
                ),
                AddressAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Descreption = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DescreptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrivacyPolicy", x => x.Id);
                table.ForeignKey(
                    name: "FK_PrivacyPolicy_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_PrivacyPolicy_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SocialMediaLinks",
            schema: "Setting",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SnapChatLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SnapChatLinkActivation = table.Column<bool>(type: "bit", nullable: true),
                LinkedInLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LinkedInActivation = table.Column<bool>(type: "bit", nullable: true),
                SiteLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SiteActivation = table.Column<bool>(type: "bit", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SocialMediaLinks", x => x.Id);
                table.ForeignKey(
                    name: "FK_SocialMediaLinks_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SocialMediaLinks_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "Status",
            schema: "Lookup",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                NameAr = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: false
                ),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Status", x => x.Id);
                table.ForeignKey(
                    name: "FK_Status_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Status_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "TermsAndConditions",
            schema: "Master",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Address = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: false
                ),
                AddressAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Descreption = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DescreptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TermsAndConditions", x => x.Id);
                table.ForeignKey(
                    name: "FK_TermsAndConditions_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_TermsAndConditions_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "Region",
            schema: "Lookup",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                FkCountryId = table.Column<int>(type: "int", nullable: false),
                Latitude = table.Column<int>(type: "int", nullable: true),
                Longitude = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Region", x => x.Id);
                table.ForeignKey(
                    name: "FK_Region_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Region_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Region_Country_FkCountryId",
                    column: x => x.FkCountryId,
                    principalSchema: "Lookup",
                    principalTable: "Country",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ProfileDefaultAction",
            schema: "Lookup",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FkDefaultActionId = table.Column<int>(type: "int", nullable: false),
                FkUserProfileId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProfileDefaultAction", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProfileDefaultAction_DefaultAction_FkDefaultActionId",
                    column: x => x.FkDefaultActionId,
                    principalSchema: "Lookup",
                    principalTable: "DefaultAction",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "RoleActionDefault",
            schema: "Lookup",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                FkRoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                FkDefaultActionId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RoleActionDefault", x => x.Id);
                table.ForeignKey(
                    name: "FK_RoleActionDefault_AspNetRoles_FkRoleId",
                    column: x => x.FkRoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_RoleActionDefault_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_RoleActionDefault_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_RoleActionDefault_DefaultAction_FkDefaultActionId",
                    column: x => x.FkDefaultActionId,
                    principalSchema: "Lookup",
                    principalTable: "DefaultAction",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "EnumValue",
            schema: "Setting",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                NameAr = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: false
                ),
                Email = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                FkEnumMainId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EnumValue", x => x.Id);
                table.ForeignKey(
                    name: "FK_EnumValue_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_EnumValue_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_EnumValue_EnumMain_FkEnumMainId",
                    column: x => x.FkEnumMainId,
                    principalSchema: "Setting",
                    principalTable: "EnumMain",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "MailTemplate",
            schema: "Setting",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Address = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: false
                ),
                AddressAr = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: false
                ),
                FkMessageTypeId = table.Column<int>(type: "int", nullable: false),
                Description = table.Column<string>(
                    type: "nvarchar(1000)",
                    maxLength: 1000,
                    nullable: false
                ),
                DescriptionAr = table.Column<string>(
                    type: "nvarchar(1000)",
                    maxLength: 1000,
                    nullable: false
                ),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MailTemplate", x => x.Id);
                table.ForeignKey(
                    name: "FK_MailTemplate_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_MailTemplate_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_MailTemplate_MessageType_FkMessageTypeId",
                    column: x => x.FkMessageTypeId,
                    principalSchema: "Lookup",
                    principalTable: "MessageType",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "MailTemplateParameter",
            schema: "Setting",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MessageTypeId = table.Column<int>(type: "int", nullable: true),
                ParameterName = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true
                ),
                ParameterNameDescription = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MailTemplateParameter", x => x.Id);
                table.ForeignKey(
                    name: "FK_MailTemplateParameter_MessageType_MessageTypeId",
                    column: x => x.MessageTypeId,
                    principalSchema: "Lookup",
                    principalTable: "MessageType",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "Survey",
            schema: "Setting",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Address_Ar = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true
                ),
                Address_En = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true
                ),
                Date_From = table.Column<DateTime>(type: "datetime2", nullable: true),
                Date_To = table.Column<DateTime>(type: "datetime2", nullable: true),
                FkMessageTypeId = table.Column<int>(type: "int", nullable: false),
                Description_Ar = table.Column<string>(
                    type: "nvarchar(4000)",
                    maxLength: 4000,
                    nullable: true
                ),
                Description_En = table.Column<string>(
                    type: "nvarchar(4000)",
                    maxLength: 4000,
                    nullable: true
                ),
                IsActive = table.Column<bool>(type: "bit", nullable: true),
                IsSendToAll = table.Column<bool>(type: "bit", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Survey", x => x.Id);
                table.ForeignKey(
                    name: "FK_Survey_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Survey_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_Survey_MessageType_FkMessageTypeId",
                    column: x => x.FkMessageTypeId,
                    principalSchema: "Lookup",
                    principalTable: "MessageType",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ContactUs",
            schema: "Master",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                NationalId = table.Column<string>(
                    type: "nvarchar(20)",
                    maxLength: 20,
                    nullable: false
                ),
                CommercialRegistrationNumber = table.Column<string>(
                    type: "nvarchar(20)",
                    maxLength: 20,
                    nullable: false
                ),
                EstablishmentName = table.Column<string>(
                    type: "nvarchar(250)",
                    maxLength: 250,
                    nullable: false
                ),
                MessageTitle = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: false
                ),
                MessageContent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                StatusId = table.Column<int>(type: "int", nullable: true),
                MessageTypeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContactUs", x => x.Id);
                table.ForeignKey(
                    name: "FK_ContactUs_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ContactUs_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ContactUs_MessageType_MessageTypeId",
                    column: x => x.MessageTypeId,
                    principalSchema: "Lookup",
                    principalTable: "MessageType",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ContactUs_Status_StatusId",
                    column: x => x.StatusId,
                    principalSchema: "Lookup",
                    principalTable: "Status",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "City",
            schema: "Lookup",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                FkRegionId = table.Column<int>(type: "int", nullable: false),
                FkCountryId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_City", x => x.Id);
                table.ForeignKey(
                    name: "FK_City_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_City_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_City_Country_FkCountryId",
                    column: x => x.FkCountryId,
                    principalSchema: "Lookup",
                    principalTable: "Country",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_City_Region_FkRegionId",
                    column: x => x.FkRegionId,
                    principalSchema: "Lookup",
                    principalTable: "Region",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "FeedBack",
            schema: "Master",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FkFeedBackId = table.Column<int>(type: "int", nullable: true),
                IsChecked = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FeedBack", x => x.Id);
                table.ForeignKey(
                    name: "FK_FeedBack_EnumValue_FkFeedBackId",
                    column: x => x.FkFeedBackId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "FeedBackResult",
            schema: "Master",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PageId = table.Column<int>(type: "int", nullable: false),
                IsHelpful = table.Column<bool>(type: "bit", nullable: false),
                Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FeedBackResult", x => x.Id);
                table.ForeignKey(
                    name: "FK_FeedBackResult_EnumValue_PageId",
                    column: x => x.PageId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "Privilege",
            schema: "Login",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FkPrivilegeId = table.Column<int>(type: "int", nullable: true),
                FkUserProfile = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Privilege", x => x.Id);
                table.ForeignKey(
                    name: "FK_Privilege_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Privilege_AspNetUserProfiles_FkUserProfile",
                    column: x => x.FkUserProfile,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Privilege_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
                table.ForeignKey(
                    name: "FK_Privilege_EnumValue_FkPrivilegeId",
                    column: x => x.FkPrivilegeId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SurveyQuestion",
            schema: "Setting",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Question_Ar = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true
                ),
                Question_En = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true
                ),
                FirstValue_Ar = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true
                ),
                FirstValue_En = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true
                ),
                SecondValue_Ar = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true
                ),
                SecondValue_En = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true
                ),
                ThirdValue_En = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true
                ),
                ThirdValue_Ar = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true
                ),
                FkSurveyId = table.Column<int>(type: "int", maxLength: 500, nullable: false),
                IsAddNewField = table.Column<bool>(type: "bit", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SurveyQuestion", x => x.Id);
                table.ForeignKey(
                    name: "FK_SurveyQuestion_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SurveyQuestion_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SurveyQuestion_Survey_FkSurveyId",
                    column: x => x.FkSurveyId,
                    principalSchema: "Setting",
                    principalTable: "Survey",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "FeedBackQuestionChecked",
            schema: "Master",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FeedBackResultId = table.Column<int>(type: "int", nullable: false),
                QuestionId = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FeedBackQuestionChecked", x => x.Id);
                table.ForeignKey(
                    name: "FK_FeedBackQuestionChecked_EnumValue_QuestionId",
                    column: x => x.QuestionId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_FeedBackQuestionChecked_FeedBackResult_FeedBackResultId",
                    column: x => x.FeedBackResultId,
                    principalSchema: "Master",
                    principalTable: "FeedBackResult",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SurveyResults",
            schema: "Setting",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FkSurveyQuestionId = table.Column<int>(type: "int", nullable: false),
                FkAnswerNumberId = table.Column<int>(type: "int", nullable: false),
                Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                ConcurrencyUpdateVersion = table.Column<byte[]>(
                    type: "rowversion",
                    rowVersion: true,
                    nullable: false
                ),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SurveyResults", x => x.Id);
                table.ForeignKey(
                    name: "FK_SurveyResults_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SurveyResults_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SurveyResults_EnumValue_FkAnswerNumberId",
                    column: x => x.FkAnswerNumberId,
                    principalSchema: "Setting",
                    principalTable: "EnumValue",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_SurveyResults_SurveyQuestion_FkSurveyQuestionId",
                    column: x => x.FkSurveyQuestionId,
                    principalSchema: "Setting",
                    principalTable: "SurveyQuestion",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.InsertData(
            table: "AspNetRoles",
            columns: new[]
            {
                "Id",
                "ConcurrencyStamp",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Name",
                "NormalizedName",
                "RoleKey",
                "RoleName",
                "RoleNameAr",
            },
            values: new object[,]
            {
                {
                    "54CC1CB4-DF10-4D5A-B089-15AE0A146765",
                    null,
                    true,
                    null,
                    null,
                    "General Director of Licensing",
                    "GENMANLIC",
                    6,
                    "GenManLic",
                    "مدير عام ادارة التراخيص",
                },
                {
                    "65A964F8-F13C-4ECD-853E-B86C1D4D72D4",
                    null,
                    true,
                    null,
                    null,
                    "Support Manager",
                    "MANSUPPORT",
                    10,
                    "ManSupport",
                    "مدير الدعم الفني",
                },
                {
                    "6e54d9c2-2703-4802-bca2-280f021c64d2",
                    null,
                    true,
                    null,
                    null,
                    "SubAdministrator",
                    "SUBADMIN",
                    2,
                    "SubAdmin",
                    "مدير نظام فرعي",
                },
                {
                    "6e5841ac-b64d-4811-8337-0994d05665d2",
                    null,
                    true,
                    null,
                    null,
                    "Director of Licensing Department",
                    "MANLIC",
                    5,
                    "ManLic",
                    "مدير ادارة التراخيص",
                },
                {
                    "92B2CFF8-E441-4AC8-819B-AEBA9A8BF891",
                    null,
                    true,
                    null,
                    null,
                    "Customer Service Employee",
                    "EMPCUSTSERV",
                    7,
                    "EmpCusServ",
                    "موظف خدمة العملاء",
                },
                {
                    "9c0159f0-4e70-4ceb-a2c8-77b287cb7d61",
                    null,
                    true,
                    null,
                    null,
                    "Applicant",
                    "APPLICANT",
                    3,
                    "Applicant",
                    "مقدم الطلب",
                },
                {
                    "ab9bf00f-18fa-42a0-ac02-a65a84d4064c",
                    null,
                    true,
                    null,
                    null,
                    "Employee License",
                    "EMPLIC",
                    4,
                    "EmpLic",
                    "موظف التراخيص",
                },
                {
                    "BA25AF3B-8CF1-439D-9290-4B6AB1FF22BA",
                    null,
                    true,
                    null,
                    null,
                    "Support Employee",
                    "EMPSUPPORT",
                    9,
                    "EmpSupport",
                    "موظف الدعم الفني",
                },
                {
                    "ef8801e0-01f7-4359-bf2f-3548ef500298",
                    null,
                    true,
                    null,
                    null,
                    "Administrator",
                    "ADMIN",
                    1,
                    "Admin",
                    "مدير النظام",
                },
                {
                    "FFBE752B-CEB1-42E8-BAF2-166333203F16",
                    null,
                    true,
                    null,
                    null,
                    "Customer Service Manager",
                    "ManCUSTSERV",
                    8,
                    "ManCusServ",
                    "مدير خدمة العملاء",
                },
            }
        );

        migrationBuilder.InsertData(
            table: "AspNetUsers",
            columns: new[]
            {
                "Id",
                "AccessFailedCount",
                "ConcurrencyStamp",
                "Email",
                "EmailConfirmed",
                "IsActive",
                "LockoutEnabled",
                "LockoutEnd",
                "NormalizedEmail",
                "NormalizedUserName",
                "PasswordHash",
                "PhoneNumber",
                "PhoneNumberConfirmed",
                "SecurityStamp",
                "TwoFactorEnabled",
                "UserName",
            },
            values: new object[,]
            {
                {
                    "16AE87EA-3EA3-4DB4-AF00-52FFC0365181",
                    0,
                    "29EF615B-F809-4E7D-A8E2-BF3AE2EFA73F",
                    "mancustserv@mancustserv.com",
                    true,
                    true,
                    false,
                    null,
                    "mancustserv@mancustserv.com",
                    "MANCUSTSERV",
                    "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                    null,
                    false,
                    "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                    false,
                    "mancustserv",
                },
                {
                    "28cc28dd-1211-41d6-b64b-38de77e1f200",
                    0,
                    "08f406a5-d024-4671-bc78-b5ee838a02c3",
                    "emplic@emplic.com",
                    true,
                    true,
                    false,
                    null,
                    "emplic@emplic.com",
                    "EMPLIC",
                    "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                    null,
                    false,
                    "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                    false,
                    "emplic",
                },
                {
                    "2E1B17B7-955F-4232-8FBC-C3269A20BD60",
                    0,
                    "4D87B4D0-9597-4957-BC32-06A1454F9735",
                    "mansupport@mansupport.com",
                    true,
                    true,
                    false,
                    null,
                    "mansupport@mansupport.com",
                    "MANSUPPORT",
                    "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                    null,
                    false,
                    "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                    false,
                    "mansupport",
                },
                {
                    "31CA605F-770C-423E-9E26-1FAB0F41089B",
                    0,
                    "303510A1-A020-48CC-9792-188E0D9E124A",
                    "empcustserv@empcustserv.com",
                    true,
                    true,
                    false,
                    null,
                    "empcustserv@empcustserv.com",
                    "EMPCUSTSERV",
                    "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                    null,
                    false,
                    "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                    false,
                    "empcustserv",
                },
                {
                    "94331C63-46F5-4C9E-8D12-243AB861B278",
                    0,
                    "AE131CBA-891F-4C95-B713-8A8768DDE3E5",
                    "genmanlic@genmanlic.com",
                    true,
                    true,
                    false,
                    null,
                    "genmanlic@genmanlic.com",
                    "GENMANLIC",
                    "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                    null,
                    false,
                    "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                    false,
                    "genmanlic",
                },
                {
                    "A48FA24C-82DE-48D6-8318-6FD891EE9320",
                    0,
                    "3CC82B0E-8764-407D-8372-449D66B5C48D",
                    "applicant@applicant.com",
                    true,
                    true,
                    false,
                    null,
                    "applicant@applicant.com",
                    "applicant",
                    "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                    null,
                    false,
                    "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                    false,
                    "applicant",
                },
                {
                    "A8AAE130-37B2-449B-B316-044ABBE172D9",
                    0,
                    "A9654863-F921-48A9-9486-63D852014E57",
                    "empsupport@empsupport.com",
                    true,
                    true,
                    false,
                    null,
                    "empsupport@empsupport.com",
                    "EMPSUPPORT",
                    "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                    null,
                    false,
                    "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                    false,
                    "empsupport",
                },
                {
                    "ab871aba-8c80-4bc0-a909-7af4e3e9294a",
                    0,
                    "d36312b8-4a6a-4e28-b127-403d308efb1e",
                    "manlic@manlic.com",
                    true,
                    true,
                    false,
                    null,
                    "manlic@manlic.com",
                    "MANLIC",
                    "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                    null,
                    false,
                    "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                    false,
                    "manlic",
                },
                {
                    "ae3f41cc-a773-4665-bbfd-441c378c6ac8",
                    0,
                    "0e4c0b9d-c5c5-4da7-a64e-2b8e7a97ca14",
                    "subadmin@subadmin.com",
                    true,
                    true,
                    false,
                    null,
                    "subadmin@subadmin.COM",
                    "subadmin",
                    "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                    null,
                    false,
                    "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                    false,
                    "subadmin",
                },
                {
                    "c424a101-51fa-42df-a688-f3d985d4a667",
                    0,
                    "f72090a4-d7ba-4e26-887f-c113e0122640",
                    "admin@admin.com",
                    true,
                    true,
                    false,
                    null,
                    "admin@admin.com",
                    "ADMIN",
                    "AQAAAAIAAYagAAAAEBawUXmhTxfYAODcqdrWiTEYD4v0ha/zl7doT7JZz9f8I7A5nAi/FEP2eMi4gvhb4Q==",
                    null,
                    false,
                    "TSOUDNZR6O32FCK6FRWCMQV4XWODAWCZ",
                    false,
                    "admin",
                },
            }
        );

        migrationBuilder.InsertData(
            schema: "Lookup",
            table: "Country",
            columns: new[]
            {
                "Id",
                "CountryKey",
                "CreationDate",
                "CreationUserId",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Name",
                "NameAr",
            },
            values: new object[]
            {
                1,
                "KSA",
                new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                null,
                true,
                null,
                null,
                "Saudi Arabia",
                "السعودية",
            }
        );

        migrationBuilder.InsertData(
            schema: "Lookup",
            table: "DefaultAction",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "Hint",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Name",
                "NameAr",
            },
            values: new object[,]
            {
                {
                    1,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    "إنشاء طلب",
                    true,
                    null,
                    null,
                    "Create",
                    "إضافة",
                },
                {
                    2,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    "تعديل طلب",
                    true,
                    null,
                    null,
                    "Update",
                    "تعديل",
                },
                {
                    3,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    "عرض طلب",
                    true,
                    null,
                    null,
                    "View",
                    "عرض",
                },
            }
        );

        migrationBuilder.InsertData(
            schema: "Setting",
            table: "EnumMain",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Name",
                "NameAr",
                "Note",
            },
            values: new object[,]
            {
                {
                    1,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Gender",
                    "الجنس",
                    null,
                },
                {
                    2,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Marital Status",
                    "الحالة الاجتماعية",
                    null,
                },
                {
                    3,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Feedbackpage",
                    "التقييم",
                    null,
                },
                {
                    4,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "PositiveFeedback",
                    "التقييم الايجابي",
                    null,
                },
                {
                    5,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "NegativeFeedback",
                    "التقييم السلبي",
                    null,
                },
                {
                    6,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "SurveyQuestionsAnswers",
                    "اجابات اسئلة الاستبيان",
                    null,
                },
                {
                    7,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Privileges",
                    "الامتيازات",
                    null,
                },
            }
        );

        migrationBuilder.InsertData(
            schema: "Lookup",
            table: "MessageType",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "MessageCode",
                "MessageTypeAr",
                "MessageTypeE",
            },
            values: new object[,]
            {
                {
                    1,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "NOTIF",
                    " المركز الإعلامي ",
                    "Media center",
                },
                {
                    2,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "REM",
                    " البريد والاشتراكات",
                    "  Mail and subscriptions ",
                },
                {
                    3,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "WARN",
                    "الفعالية ",
                    "Event",
                },
                {
                    4,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "WARN2",
                    "مركز الدعم والمساعدة ",
                    " Support and help center ",
                },
                {
                    5,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "WARN3",
                    "تغيير الباسورد",
                    "Change Password",
                },
                {
                    6,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "WARN4",
                    "التوظيف",
                    "Jobs",
                },
                {
                    7,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "WARN5",
                    "الخدمات الالكترونية",
                    "Electronic services",
                },
                {
                    8,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "WARN6",
                    "سياسة الاستخدام",
                    "Usage policy",
                },
                {
                    9,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "WARN9",
                    "الاخبار ",
                    "News",
                },
                {
                    10,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "WARN7",
                    "ارسال كلمة المرور",
                    "Send password",
                },
            }
        );

        migrationBuilder.InsertData(
            schema: "Lookup",
            table: "Status",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Name",
                "NameAr",
            },
            values: new object[,]
            {
                {
                    1,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Draft",
                    "مسودة",
                },
                {
                    2,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Under Processing",
                    "قيد الدراسة",
                },
                {
                    3,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Pending completion of requirements",
                    "بانتظار استكمال المتطلبات",
                },
                {
                    4,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Pending invoice payment",
                    "بانتظار سداد الفاتورة",
                },
                {
                    5,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "License issued",
                    "تم إصدار الترخيص",
                },
                {
                    6,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Request closed – payment invoice expired",
                    "طلب مغلق لانتهاء فاتورة السداد",
                },
                {
                    7,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Request Rejected",
                    "طلب مرفوض",
                },
                {
                    8,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Pending attachment of Civil Defense license",
                    "بانتظار ارفاق رخصة الدفاع المدني ",
                },
                {
                    9,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Pending request selection",
                    "بانتظار انتقاء الطلب",
                },
                {
                    10,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Awaiting responsible decision",
                    "بانتظار قرار المسئول",
                },
                {
                    11,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Awaiting Manager decision",
                    "بانتظار قرار المدير",
                },
                {
                    12,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Awaiting General Manager decision",
                    "بانتظار قرار المدير العام",
                },
                {
                    13,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Returned after completing requirements",
                    "معاد بعد استكمال المتطلبات",
                },
                {
                    14,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Awaiting modification",
                    "بانتظار التعديل",
                },
                {
                    15,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "Returned after modification",
                    "معاد بعد التعديل",
                },
            }
        );

        migrationBuilder.InsertData(
            table: "AspNetUserProfiles",
            columns: new[]
            {
                "Id",
                "Address",
                "CanPrint",
                "CommissionName",
                "CreationDate",
                "CreationUserId",
                "Email",
                "FirstName",
                "FirstNameAr",
                "FkCityId",
                "FkGenderId",
                "FkUserId",
                "FullName",
                "FullNameAr",
                "IsActive",
                "IsEmailVerified",
                "IsEventLeader",
                "IsPhoneVerified",
                "IsSecret",
                "IsVacation",
                "JobTitle",
                "JobTitleAr",
                "LastName",
                "LastNameAr",
                "LastUpdateDate",
                "LastUpdateUserId",
                "ManagementName",
                "MiddleName",
                "MiddleNameAr",
                "NationalId",
                "PassportNumber",
                "Phone",
                "PhoneNumber",
                "ProfilePhoto",
            },
            values: new object[,]
            {
                {
                    1,
                    "شارع العليا",
                    false,
                    null,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    "admin@admin.com",
                    "System",
                    "مدير",
                    null,
                    1,
                    "c424a101-51fa-42df-a688-f3d985d4a667",
                    "System Admin",
                    "مدير النظام",
                    true,
                    false,
                    null,
                    false,
                    true,
                    false,
                    "مدير النظام",
                    null,
                    "Admin",
                    "النظام",
                    null,
                    null,
                    "الإدارة",
                    " ",
                    "",
                    "1287652987",
                    "a5656776",
                    "0533111111",
                    "0533111111",
                    null,
                },
                {
                    2,
                    "شارع العليا",
                    false,
                    null,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    "subadmin@subadmin.com",
                    "Sub",
                    "مدير",
                    null,
                    1,
                    "ae3f41cc-a773-4665-bbfd-441c378c6ac8",
                    "Sub System Admin",
                    "مدير فرعي النظام",
                    true,
                    false,
                    null,
                    false,
                    true,
                    false,
                    "مدير فرعي النظام",
                    null,
                    "Admin",
                    "النظام",
                    null,
                    null,
                    "الإدارة",
                    "System",
                    "فرعي",
                    "1287652987",
                    "a5656776",
                    "0533111111",
                    "0533111111",
                    null,
                },
                {
                    3,
                    "شارع العليا",
                    false,
                    null,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    "Applicant@Applicant.com",
                    "Applicant",
                    "مقدم",
                    null,
                    1,
                    "A48FA24C-82DE-48D6-8318-6FD891EE9320",
                    "System Admin",
                    "مدير الطلب",
                    true,
                    false,
                    null,
                    false,
                    true,
                    false,
                    "مقدم الطلب",
                    null,
                    "",
                    "",
                    null,
                    null,
                    "Portal",
                    " ",
                    "",
                    "1287652987",
                    "a5656776",
                    "0533111111",
                    "0533111111",
                    null,
                },
                {
                    4,
                    "شارع العليا",
                    false,
                    null,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    "emplic@emplic.com",
                    "employee License",
                    "موظف تراخيص",
                    null,
                    1,
                    "28cc28dd-1211-41d6-b64b-38de77e1f200",
                    "Employee License",
                    "موظف التراخيص",
                    true,
                    false,
                    null,
                    false,
                    true,
                    false,
                    "موظف التراخيص",
                    null,
                    "",
                    "",
                    null,
                    null,
                    "License",
                    " ",
                    "",
                    "1287652987",
                    "a5656776",
                    "0533111111",
                    "0533111111",
                    null,
                },
                {
                    5,
                    "شارع العليا",
                    false,
                    null,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    "emplic@emplic.com",
                    "Manager License",
                    "مدير ادارة تراخيص",
                    null,
                    1,
                    "ab871aba-8c80-4bc0-a909-7af4e3e9294a",
                    "Manager License",
                    "مدير ادارة التراخيص",
                    true,
                    false,
                    null,
                    false,
                    true,
                    false,
                    "مدير ادارة التراخيص",
                    null,
                    "",
                    "",
                    null,
                    null,
                    "License",
                    " ",
                    "",
                    "1287652987",
                    "a5656776",
                    "0533111111",
                    "0533111111",
                    null,
                },
            }
        );

        migrationBuilder.InsertData(
            schema: "Setting",
            table: "EnumValue",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "Email",
                "FkEnumMainId",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Name",
                "NameAr",
            },
            values: new object[,]
            {
                {
                    1,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    1,
                    true,
                    null,
                    null,
                    "Male",
                    "ذكر",
                },
                {
                    2,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    1,
                    true,
                    null,
                    null,
                    "Female",
                    "انثى",
                },
                {
                    3,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    2,
                    true,
                    null,
                    null,
                    "Single",
                    "اعزب",
                },
                {
                    4,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    2,
                    true,
                    null,
                    null,
                    "Married ",
                    "متزوج",
                },
                {
                    5,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    3,
                    true,
                    null,
                    null,
                    "Terms And Condition",
                    "الشروط و الأحكام",
                },
                {
                    6,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    3,
                    true,
                    null,
                    null,
                    "Contact Us",
                    "تواصل معنا",
                },
                {
                    7,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    3,
                    true,
                    null,
                    null,
                    "FAQs",
                    "أجوبتنا",
                },
                {
                    8,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    3,
                    true,
                    null,
                    null,
                    "Events Schedule",
                    "جدول الفعاليات",
                },
                {
                    9,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    3,
                    true,
                    null,
                    null,
                    "Recruitment",
                    "التوظيف",
                },
                {
                    10,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    3,
                    true,
                    null,
                    null,
                    "Career Opportunities",
                    "الوظائف الشاغرة",
                },
                {
                    11,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    3,
                    true,
                    null,
                    null,
                    "News",
                    "الأخبار",
                },
                {
                    12,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    3,
                    true,
                    null,
                    null,
                    "Privacy Policy",
                    "سياسة الخصوصية",
                },
                {
                    13,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    4,
                    true,
                    null,
                    null,
                    "Found Page Helpful And Clear",
                    "وجدت الصفحة مفيدة وواضحة",
                },
                {
                    14,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    4,
                    true,
                    null,
                    null,
                    "Easy Access To Info",
                    "تمكنت من الوصول للمعلومات بسهولة",
                },
                {
                    15,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    4,
                    true,
                    null,
                    null,
                    "Browsing the page is comfortable and easy",
                    "تصفح الصفحة مريح وسهل",
                },
                {
                    16,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    4,
                    true,
                    null,
                    null,
                    "The content is consistent on this page",
                    "صياغة المحتوى متقن في هذه الصفحة",
                },
                {
                    17,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    4,
                    true,
                    null,
                    null,
                    "Other Reason",
                    "سبب آخر",
                },
                {
                    18,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    5,
                    true,
                    null,
                    null,
                    "Content Unclear",
                    "المحتوى غير مفهوم",
                },
                {
                    19,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    5,
                    true,
                    null,
                    null,
                    "couldn't find the info you need",
                    "لم أتمكن من إيجاد المعلومات المراد الحصول عليها",
                },
                {
                    20,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    5,
                    true,
                    null,
                    null,
                    "Difficult To Read while browsing this page",
                    "وجدت صعوبة في القراءة عند تصفح هذه الصفحة",
                },
                {
                    21,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    5,
                    true,
                    null,
                    null,
                    "Faced a technical  Issue",
                    "واجهت مشكلة تقنية",
                },
                {
                    22,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    5,
                    true,
                    null,
                    null,
                    "Other Reason ",
                    "سبب آخر",
                },
                {
                    23,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    6,
                    true,
                    null,
                    null,
                    "FirstAnswer",
                    "الإجابة الاولى",
                },
                {
                    24,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    6,
                    true,
                    null,
                    null,
                    "SecondAnswer",
                    "الإجابة الثانية",
                },
                {
                    25,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    6,
                    true,
                    null,
                    null,
                    "ThirdAnswer",
                    "الإجابة الثالثة",
                },
                {
                    26,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    7,
                    true,
                    null,
                    null,
                    "Electronic Services",
                    "الخدمات الإلكترونية",
                },
                {
                    27,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    7,
                    true,
                    null,
                    null,
                    "Promotion",
                    "الترويج",
                },
                {
                    28,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    7,
                    true,
                    null,
                    null,
                    "Setting",
                    "الاعدادات",
                },
                {
                    29,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    7,
                    true,
                    null,
                    null,
                    "Media Center",
                    "المركز الإعلامي",
                },
                {
                    30,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    7,
                    true,
                    null,
                    null,
                    "Usage Policy",
                    "سياسة الاستخدام",
                },
                {
                    31,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    7,
                    true,
                    null,
                    null,
                    "Support Center",
                    "مركز الدعم والمساعدة",
                },
                {
                    32,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    7,
                    true,
                    null,
                    null,
                    "Mail Subscriptions",
                    "البريد والاشتراكات",
                },
                {
                    33,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    7,
                    true,
                    null,
                    null,
                    "EventsSchedule",
                    "جدول الفعاليات",
                },
                {
                    34,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    null,
                    7,
                    true,
                    null,
                    null,
                    "Recruitment",
                    "التوظيف",
                },
            }
        );

        migrationBuilder.InsertData(
            schema: "Setting",
            table: "MailTemplate",
            columns: new[]
            {
                "Id",
                "Address",
                "AddressAr",
                "CreationDate",
                "CreationUserId",
                "Description",
                "DescriptionAr",
                "FkMessageTypeId",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
            },
            values: new object[,]
            {
                {
                    3,
                    "Event Template",
                    "قالب الفعالية",
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    "Event: @EVENT_NAME will be held on @EVENT_LOCATION at @EVENT_DATE",
                    "الفعالية: @EVENT_NAME ستقام في @EVENT_LOCATION الساعة @EVENT_DATE",
                    3,
                    true,
                    null,
                    null,
                },
                {
                    5,
                    "Change Password Template",
                    "قالب تغيير كلمة المرور",
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    "Hello @USER_NAME, You have requested to reset your account password. Please click the button below to reset your password. This link is valid for 4 Minutes only.",
                    "مرحبًا @USER_NAME، لقد طلبت إعادة تعيين كلمة المرور الخاصة بحسابك. الرجاء الضغط على الزر أدناه لإعادة تعيين كلمة المرور. هذا الرابط صالح لمدة 4 دقائق فقط.",
                    5,
                    true,
                    null,
                    null,
                },
                {
                    6,
                    "Job Application Template",
                    "قالب التوظيف",
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    "Dear customer, we would like to inform you that a new job has been added called: @JOB_NAME ",
                    "عزيزي العميل، نود إبلاغك بأنه تمت إضافة وظيفة جديدة بعنوان: @JOB_NAME",
                    6,
                    true,
                    null,
                    null,
                },
                {
                    7,
                    "Electronic Services Template",
                    "قالب الخدمات الإلكترونية",
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    "Dear customer, we would like to inform you that a new job has been added called: @SERVICE_NAME, This service provides @SERVICE_DESCRIPTION ",
                    "عزيزي العميل، نود إبلاغك بأنه تمت إضافة خدمة جديدة بعنوان: @SERVICE_NAME، وتوفر هذه الخدمة @SERVICE_DESCRIPTION",
                    7,
                    true,
                    null,
                    null,
                },
                {
                    9,
                    "News Template",
                    "قالب الأخبار",
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    "Latest News: '@NEWS_TITLE' has been published. Read more at @NEWS_LINK on @NEWS_DATE.",
                    "آخر الأخبار: '@NEWS_TITLE' تم نشره. لمعرفة المزيد، تفضل بزيارة @NEWS_LINK بتاريخ @NEWS_DATE.",
                    9,
                    true,
                    null,
                    null,
                },
                {
                    10,
                    "Send Password Template",
                    "قالب ارسال كلمة المرور",
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    "Hello @USER_NAME, here are your login details (password) to access the system. You can now log in.",
                    "مرحبًا @USER_NAME، هذه هي بيانات الدخول الخاصة بك (كلمة المرور) لاستخدام النظام. يمكنك تسجيل الدخول .",
                    10,
                    true,
                    null,
                    null,
                },
            }
        );

        migrationBuilder.InsertData(
            schema: "Lookup",
            table: "RoleActionDefault",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "FkDefaultActionId",
                "FkRoleId",
                "LastUpdateDate",
                "LastUpdateUserId",
            },
            values: new object[,]
            {
                {
                    1,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    1,
                    "ef8801e0-01f7-4359-bf2f-3548ef500298",
                    null,
                    null,
                },
                {
                    2,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    2,
                    "ef8801e0-01f7-4359-bf2f-3548ef500298",
                    null,
                    null,
                },
                {
                    3,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    1,
                    "6e54d9c2-2703-4802-bca2-280f021c64d2",
                    null,
                    null,
                },
                {
                    4,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    2,
                    "6e54d9c2-2703-4802-bca2-280f021c64d2",
                    null,
                    null,
                },
                {
                    5,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    1,
                    "9c0159f0-4e70-4ceb-a2c8-77b287cb7d61",
                    null,
                    null,
                },
                {
                    6,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    2,
                    "9c0159f0-4e70-4ceb-a2c8-77b287cb7d61",
                    null,
                    null,
                },
            }
        );

        migrationBuilder.InsertData(
            schema: "Login",
            table: "Privilege",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "FkPrivilegeId",
                "FkUserProfile",
                "LastUpdateDate",
                "LastUpdateUserId",
            },
            values: new object[,]
            {
                {
                    1,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    26,
                    1,
                    null,
                    null,
                },
                {
                    2,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    27,
                    1,
                    null,
                    null,
                },
                {
                    3,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    28,
                    1,
                    null,
                    null,
                },
                {
                    4,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    29,
                    1,
                    null,
                    null,
                },
                {
                    5,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    30,
                    1,
                    null,
                    null,
                },
                {
                    6,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    31,
                    1,
                    null,
                    null,
                },
                {
                    7,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    32,
                    1,
                    null,
                    null,
                },
                {
                    8,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    33,
                    1,
                    null,
                    null,
                },
                {
                    9,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    34,
                    1,
                    null,
                    null,
                },
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_AboutUs_CreationUserId",
            schema: "Master",
            table: "AboutUs",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AboutUs_LastUpdateUserId",
            schema: "Master",
            table: "AboutUs",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AspNetRoleClaims_RoleId",
            table: "AspNetRoleClaims",
            column: "RoleId"
        );

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "AspNetRoles",
            column: "NormalizedName",
            unique: true,
            filter: "[NormalizedName] IS NOT NULL"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserAuditing_UserId",
            table: "AspNetUserAuditing",
            column: "UserId",
            unique: true
        );

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserClaims_UserId",
            table: "AspNetUserClaims",
            column: "UserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLoginHistory_UserId",
            table: "AspNetUserLoginHistory",
            column: "UserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLogins_UserId",
            table: "AspNetUserLogins",
            column: "UserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserOtpHistory_UserId",
            table: "AspNetUserOtpHistory",
            column: "UserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserProfiles_CreationUserId",
            table: "AspNetUserProfiles",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserProfiles_FkCityId",
            table: "AspNetUserProfiles",
            column: "FkCityId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserProfiles_FkUserId",
            table: "AspNetUserProfiles",
            column: "FkUserId",
            unique: true
        );

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserProfiles_LastUpdateUserId",
            table: "AspNetUserProfiles",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserRoles_RoleId",
            table: "AspNetUserRoles",
            column: "RoleId"
        );

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "AspNetUsers",
            column: "NormalizedEmail"
        );

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "AspNetUsers",
            column: "NormalizedUserName",
            unique: true,
            filter: "[NormalizedUserName] IS NOT NULL"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserSecurity_UserId",
            table: "AspNetUserSecurity",
            column: "UserId",
            unique: true
        );

        migrationBuilder.CreateIndex(
            name: "IX_City_CreationUserId",
            schema: "Lookup",
            table: "City",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_City_FkCountryId",
            schema: "Lookup",
            table: "City",
            column: "FkCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_City_FkRegionId",
            schema: "Lookup",
            table: "City",
            column: "FkRegionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_City_LastUpdateUserId",
            schema: "Lookup",
            table: "City",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ContactUs_CreationUserId",
            schema: "Master",
            table: "ContactUs",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ContactUs_LastUpdateUserId",
            schema: "Master",
            table: "ContactUs",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ContactUs_MessageTypeId",
            schema: "Master",
            table: "ContactUs",
            column: "MessageTypeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ContactUs_StatusId",
            schema: "Master",
            table: "ContactUs",
            column: "StatusId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Country_CreationUserId",
            schema: "Lookup",
            table: "Country",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Country_LastUpdateUserId",
            schema: "Lookup",
            table: "Country",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_DefaultAction_CreationUserId",
            schema: "Lookup",
            table: "DefaultAction",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_DefaultAction_LastUpdateUserId",
            schema: "Lookup",
            table: "DefaultAction",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EnumMain_CreationUserId",
            schema: "Setting",
            table: "EnumMain",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EnumMain_LastUpdateUserId",
            schema: "Setting",
            table: "EnumMain",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EnumValue_CreationUserId",
            schema: "Setting",
            table: "EnumValue",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EnumValue_FkEnumMainId",
            schema: "Setting",
            table: "EnumValue",
            column: "FkEnumMainId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EnumValue_LastUpdateUserId",
            schema: "Setting",
            table: "EnumValue",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EventType_CreationUserId",
            schema: "Lookup",
            table: "EventType",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EventType_LastUpdateUserId",
            schema: "Lookup",
            table: "EventType",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Faq_CreationUserId",
            schema: "Master",
            table: "Faq",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Faq_LastUpdateUserId",
            schema: "Master",
            table: "Faq",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_FeedBack_FkFeedBackId",
            schema: "Master",
            table: "FeedBack",
            column: "FkFeedBackId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_FeedBackQuestionChecked_FeedBackResultId",
            schema: "Master",
            table: "FeedBackQuestionChecked",
            column: "FeedBackResultId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_FeedBackQuestionChecked_QuestionId",
            schema: "Master",
            table: "FeedBackQuestionChecked",
            column: "QuestionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_FeedBackResult_PageId",
            schema: "Master",
            table: "FeedBackResult",
            column: "PageId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_MailTemplate_CreationUserId",
            schema: "Setting",
            table: "MailTemplate",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_MailTemplate_FkMessageTypeId",
            schema: "Setting",
            table: "MailTemplate",
            column: "FkMessageTypeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_MailTemplate_LastUpdateUserId",
            schema: "Setting",
            table: "MailTemplate",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_MailTemplateParameter_MessageTypeId",
            schema: "Setting",
            table: "MailTemplateParameter",
            column: "MessageTypeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_MessageType_CreationUserId",
            schema: "Lookup",
            table: "MessageType",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_MessageType_LastUpdateUserId",
            schema: "Lookup",
            table: "MessageType",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Nationality_CreationUserId",
            schema: "Lookup",
            table: "Nationality",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Nationality_LastUpdateUserId",
            schema: "Lookup",
            table: "Nationality",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_PrivacyPolicy_CreationUserId",
            schema: "Master",
            table: "PrivacyPolicy",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_PrivacyPolicy_LastUpdateUserId",
            schema: "Master",
            table: "PrivacyPolicy",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Privilege_CreationUserId",
            schema: "Login",
            table: "Privilege",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Privilege_FkPrivilegeId",
            schema: "Login",
            table: "Privilege",
            column: "FkPrivilegeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Privilege_FkUserProfile",
            schema: "Login",
            table: "Privilege",
            column: "FkUserProfile"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Privilege_LastUpdateUserId",
            schema: "Login",
            table: "Privilege",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ProfileDefaultAction_FkDefaultActionId",
            schema: "Lookup",
            table: "ProfileDefaultAction",
            column: "FkDefaultActionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Region_CreationUserId",
            schema: "Lookup",
            table: "Region",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Region_FkCountryId",
            schema: "Lookup",
            table: "Region",
            column: "FkCountryId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Region_LastUpdateUserId",
            schema: "Lookup",
            table: "Region",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_RoleActionDefault_CreationUserId",
            schema: "Lookup",
            table: "RoleActionDefault",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_RoleActionDefault_FkDefaultActionId",
            schema: "Lookup",
            table: "RoleActionDefault",
            column: "FkDefaultActionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_RoleActionDefault_FkRoleId",
            schema: "Lookup",
            table: "RoleActionDefault",
            column: "FkRoleId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_RoleActionDefault_LastUpdateUserId",
            schema: "Lookup",
            table: "RoleActionDefault",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SocialMediaLinks_CreationUserId",
            schema: "Setting",
            table: "SocialMediaLinks",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SocialMediaLinks_LastUpdateUserId",
            schema: "Setting",
            table: "SocialMediaLinks",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Status_CreationUserId",
            schema: "Lookup",
            table: "Status",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Status_LastUpdateUserId",
            schema: "Lookup",
            table: "Status",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Survey_CreationUserId",
            schema: "Setting",
            table: "Survey",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Survey_FkMessageTypeId",
            schema: "Setting",
            table: "Survey",
            column: "FkMessageTypeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Survey_LastUpdateUserId",
            schema: "Setting",
            table: "Survey",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SurveyQuestion_CreationUserId",
            schema: "Setting",
            table: "SurveyQuestion",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SurveyQuestion_FkSurveyId",
            schema: "Setting",
            table: "SurveyQuestion",
            column: "FkSurveyId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SurveyQuestion_LastUpdateUserId",
            schema: "Setting",
            table: "SurveyQuestion",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SurveyResults_CreationUserId",
            schema: "Setting",
            table: "SurveyResults",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SurveyResults_FkAnswerNumberId",
            schema: "Setting",
            table: "SurveyResults",
            column: "FkAnswerNumberId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SurveyResults_FkSurveyQuestionId",
            schema: "Setting",
            table: "SurveyResults",
            column: "FkSurveyQuestionId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SurveyResults_LastUpdateUserId",
            schema: "Setting",
            table: "SurveyResults",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TermsAndConditions_CreationUserId",
            schema: "Master",
            table: "TermsAndConditions",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TermsAndConditions_LastUpdateUserId",
            schema: "Master",
            table: "TermsAndConditions",
            column: "LastUpdateUserId"
        );

        migrationBuilder.AddForeignKey(
            name: "FK_AboutUs_AspNetUserProfiles_CreationUserId",
            schema: "Master",
            table: "AboutUs",
            column: "CreationUserId",
            principalTable: "AspNetUserProfiles",
            principalColumn: "Id"
        );

        migrationBuilder.AddForeignKey(
            name: "FK_AboutUs_AspNetUserProfiles_LastUpdateUserId",
            schema: "Master",
            table: "AboutUs",
            column: "LastUpdateUserId",
            principalTable: "AspNetUserProfiles",
            principalColumn: "Id"
        );

        migrationBuilder.AddForeignKey(
            name: "FK_AspNetUserProfiles_City_FkCityId",
            table: "AspNetUserProfiles",
            column: "FkCityId",
            principalSchema: "Lookup",
            principalTable: "City",
            principalColumn: "Id"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_City_AspNetUserProfiles_CreationUserId",
            schema: "Lookup",
            table: "City"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_City_AspNetUserProfiles_LastUpdateUserId",
            schema: "Lookup",
            table: "City"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_Country_AspNetUserProfiles_CreationUserId",
            schema: "Lookup",
            table: "Country"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_Country_AspNetUserProfiles_LastUpdateUserId",
            schema: "Lookup",
            table: "Country"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_Region_AspNetUserProfiles_CreationUserId",
            schema: "Lookup",
            table: "Region"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_Region_AspNetUserProfiles_LastUpdateUserId",
            schema: "Lookup",
            table: "Region"
        );

        migrationBuilder.DropTable(name: "AboutUs", schema: "Master");

        migrationBuilder.DropTable(name: "AspNetRoleClaims");

        migrationBuilder.DropTable(name: "AspNetUserAuditing");

        migrationBuilder.DropTable(name: "AspNetUserClaims");

        migrationBuilder.DropTable(name: "AspNetUserLoginHistory");

        migrationBuilder.DropTable(name: "AspNetUserLogins");

        migrationBuilder.DropTable(name: "AspNetUserOtpHistory");

        migrationBuilder.DropTable(name: "AspNetUserRoles");

        migrationBuilder.DropTable(name: "AspNetUserSecurity");

        migrationBuilder.DropTable(name: "AspNetUserTokens");

        migrationBuilder.DropTable(name: "ContactUs", schema: "Master");

        migrationBuilder.DropTable(name: "EventType", schema: "Lookup");

        migrationBuilder.DropTable(name: "Faq", schema: "Master");

        migrationBuilder.DropTable(name: "FeedBack", schema: "Master");

        migrationBuilder.DropTable(name: "FeedBackQuestionChecked", schema: "Master");

        migrationBuilder.DropTable(name: "MailTemplate", schema: "Setting");

        migrationBuilder.DropTable(name: "MailTemplateParameter", schema: "Setting");

        migrationBuilder.DropTable(name: "Nationality", schema: "Lookup");

        migrationBuilder.DropTable(name: "PrivacyPolicy", schema: "Master");

        migrationBuilder.DropTable(name: "Privilege", schema: "Login");

        migrationBuilder.DropTable(name: "ProfileDefaultAction", schema: "Lookup");

        migrationBuilder.DropTable(name: "Rate", schema: "Master");

        migrationBuilder.DropTable(name: "RoleActionDefault", schema: "Lookup");

        migrationBuilder.DropTable(name: "SocialMediaLinks", schema: "Setting");

        migrationBuilder.DropTable(name: "Subscribe", schema: "Master");

        migrationBuilder.DropTable(name: "SurveyResults", schema: "Setting");

        migrationBuilder.DropTable(name: "TermsAndConditions", schema: "Master");

        migrationBuilder.DropTable(name: "Status", schema: "Lookup");

        migrationBuilder.DropTable(name: "FeedBackResult", schema: "Master");

        migrationBuilder.DropTable(name: "AspNetRoles");

        migrationBuilder.DropTable(name: "DefaultAction", schema: "Lookup");

        migrationBuilder.DropTable(name: "SurveyQuestion", schema: "Setting");

        migrationBuilder.DropTable(name: "EnumValue", schema: "Setting");

        migrationBuilder.DropTable(name: "Survey", schema: "Setting");

        migrationBuilder.DropTable(name: "EnumMain", schema: "Setting");

        migrationBuilder.DropTable(name: "MessageType", schema: "Lookup");

        migrationBuilder.DropTable(name: "AspNetUserProfiles");

        migrationBuilder.DropTable(name: "AspNetUsers");

        migrationBuilder.DropTable(name: "City", schema: "Lookup");

        migrationBuilder.DropTable(name: "Region", schema: "Lookup");

        migrationBuilder.DropTable(name: "Country", schema: "Lookup");
    }
}
