using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RespectCounter.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiration = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DomainUsers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    AvatarUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DomainUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DomainUsers_AspNetUsers_Id",
                        column: x => x.Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DomainUsers_DomainUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DomainUsers_DomainUsers_LastUpdatedById",
                        column: x => x.LastUpdatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Persons",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NickName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Profession = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AvatarUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Birthday = table.Column<DateOnly>(type: "date", nullable: true),
                    DeathDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Persons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Persons_DomainUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Persons_DomainUsers_LastUpdatedById",
                        column: x => x.LastUpdatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tags_DomainUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tags_DomainUsers_LastUpdatedById",
                        column: x => x.LastUpdatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Activities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Source = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Activities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Activities_DomainUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Activities_DomainUsers_LastUpdatedById",
                        column: x => x.LastUpdatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Activities_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PersonReactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReactionType = table.Column<int>(type: "int", nullable: false),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonReactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonReactions_DomainUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PersonReactions_DomainUsers_LastUpdatedById",
                        column: x => x.LastUpdatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PersonReactions_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PersonTag",
                columns: table => new
                {
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TagId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonTag", x => new { x.PersonId, x.TagId });
                    table.ForeignKey(
                        name: "FK_PersonTag_DomainUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PersonTag_DomainUsers_LastUpdatedById",
                        column: x => x.LastUpdatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PersonTag_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PersonTag_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserFavoriteTags",
                columns: table => new
                {
                    FavoriteTagsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    User1Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserFavoriteTags", x => new { x.FavoriteTagsId, x.User1Id });
                    table.ForeignKey(
                        name: "FK_UserFavoriteTags_DomainUsers_User1Id",
                        column: x => x.User1Id,
                        principalTable: "DomainUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserFavoriteTags_Tags_FavoriteTagsId",
                        column: x => x.FavoriteTagsId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRecentlyBrowsedTags",
                columns: table => new
                {
                    RecentlyBrowsedTagsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRecentlyBrowsedTags", x => new { x.RecentlyBrowsedTagsId, x.UserId });
                    table.ForeignKey(
                        name: "FK_UserRecentlyBrowsedTags_DomainUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "DomainUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRecentlyBrowsedTags_Tags_RecentlyBrowsedTagsId",
                        column: x => x.RecentlyBrowsedTagsId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ActivityReactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReactionType = table.Column<int>(type: "int", nullable: false),
                    ActivityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityReactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActivityReactions_Activities_ActivityId",
                        column: x => x.ActivityId,
                        principalTable: "Activities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ActivityReactions_DomainUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ActivityReactions_DomainUsers_LastUpdatedById",
                        column: x => x.LastUpdatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ActivityTags",
                columns: table => new
                {
                    ActivityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TagId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityTags", x => new { x.ActivityId, x.TagId });
                    table.ForeignKey(
                        name: "FK_ActivityTags_Activities_ActivityId",
                        column: x => x.ActivityId,
                        principalTable: "Activities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ActivityTags_DomainUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ActivityTags_DomainUsers_LastUpdatedById",
                        column: x => x.LastUpdatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ActivityTags_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DirectChildrenCount = table.Column<int>(type: "int", nullable: false),
                    AllChildrenCount = table.Column<int>(type: "int", nullable: false),
                    ActivityId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comment_Activities_ActivityId",
                        column: x => x.ActivityId,
                        principalTable: "Activities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Comment_Comment_ParentId",
                        column: x => x.ParentId,
                        principalTable: "Comment",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Comment_DomainUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Comment_DomainUsers_LastUpdatedById",
                        column: x => x.LastUpdatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Comment_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "CommentReactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReactionType = table.Column<int>(type: "int", nullable: false),
                    CommentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommentReactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CommentReactions_Comment_CommentId",
                        column: x => x.CommentId,
                        principalTable: "Comment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CommentReactions_DomainUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CommentReactions_DomainUsers_LastUpdatedById",
                        column: x => x.LastUpdatedById,
                        principalTable: "DomainUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { new Guid("3adfddfc-bd7d-446e-aca3-a43a0cae24c1"), null, "Admin", null },
                    { new Guid("d14c502f-7c52-4410-a0e4-fef990b4a89c"), null, "User", null }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RefreshToken", "RefreshTokenExpiration", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), 0, "6c65b3d4-7a56-4c8e-9ebc-cf367c82acb8", null, false, false, null, null, "SYSTEM_USER", null, null, false, null, null, null, false, "system_user" },
                    { new Guid("21494119-18bc-48c6-8a22-a90f621ef5a7"), 0, "c5e6bd10-8d2a-476c-8672-e710c84edbb2", "admin@example.com", true, false, null, "ADMIN@EXAMPLE.COM", "ADMIN", "AQAAAAIAAYagAAAAENqp+Yj8p8DEur6zT1h24GuMnbs1qqABzqSLQJ+xzuRgTq2LDPFQsAL9ekvSJgAvkw==", null, false, null, null, "2c13920c-968d-4288-b0c1-f726796b5f85", false, "admin" },
                    { new Guid("6b6a026f-3dc7-440b-8678-5e256e0d2dbd"), 0, "d9b0ffff-2054-42a4-9915-ee497d39ea7e", "user@example.com", true, false, null, "USER@EXAMPLE.COM", "USER", "AQAAAAIAAYagAAAAEF3bJPkWsUzhJTtff9aJ54apqlgTMC6MqR34y8yHFRVDNFXLPRuTU+INDw5P64Jxrw==", null, false, null, null, "ba51422f-fda9-47a0-984f-540e106694f4", false, "user" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { new Guid("3adfddfc-bd7d-446e-aca3-a43a0cae24c1"), new Guid("21494119-18bc-48c6-8a22-a90f621ef5a7") },
                    { new Guid("d14c502f-7c52-4410-a0e4-fef990b4a89c"), new Guid("6b6a026f-3dc7-440b-8678-5e256e0d2dbd") }
                });

            migrationBuilder.InsertData(
                table: "DomainUsers",
                columns: new[] { "Id", "AvatarUrl", "Created", "CreatedById", "Deleted", "LastUpdated", "LastUpdatedById", "Username" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), null, new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8423), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8423), new Guid("00000000-0000-0000-0000-000000000001"), "System" },
                    { new Guid("21494119-18bc-48c6-8a22-a90f621ef5a7"), null, new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8423), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8423), new Guid("00000000-0000-0000-0000-000000000001"), "admin" },
                    { new Guid("6b6a026f-3dc7-440b-8678-5e256e0d2dbd"), null, new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8423), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8423), new Guid("00000000-0000-0000-0000-000000000001"), "user" }
                });

            migrationBuilder.InsertData(
                table: "Persons",
                columns: new[] { "Id", "AvatarUrl", "Birthday", "Created", "CreatedById", "DeathDate", "Deleted", "Description", "FirstName", "LastName", "LastUpdated", "LastUpdatedById", "Nationality", "NickName", "Profession", "Status" },
                values: new object[,]
                {
                    { new Guid("4672782c-b355-48d5-8a83-44bb34de4289"), null, new DateOnly(1972, 5, 16), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4345), new Guid("00000000-0000-0000-0000-000000000001"), new DateOnly(1, 1, 1), false, "Test desc", "Andrzej", "Duda", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4345), new Guid("00000000-0000-0000-0000-000000000001"), "Polish", "", "Politician", 1 },
                    { new Guid("6091e4cf-d655-4da3-9211-0fac7d23a7c4"), null, new DateOnly(1957, 4, 22), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4354), new Guid("00000000-0000-0000-0000-000000000001"), new DateOnly(1, 1, 1), false, "Test desc", "Donald", "Tusk", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4354), new Guid("00000000-0000-0000-0000-000000000001"), "Polish", "", "Politician", 1 },
                    { new Guid("893dfb99-d790-447a-b5f9-4970dd53662b"), null, new DateOnly(1984, 12, 7), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4337), new Guid("00000000-0000-0000-0000-000000000001"), new DateOnly(1, 1, 1), false, "Test desc", "Robert", "Kubica", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4337), new Guid("00000000-0000-0000-0000-000000000001"), "Polish", "", "Racer", 0 },
                    { new Guid("912b3f2e-7311-4141-8134-03088c19cddf"), null, new DateOnly(1988, 8, 21), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4243), new Guid("00000000-0000-0000-0000-000000000001"), new DateOnly(1, 1, 1), false, "Test desc", "Robert", "Lewandowski", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4243), new Guid("00000000-0000-0000-0000-000000000001"), "Polish", "Lewy", "Footballer", 1 }
                });

            migrationBuilder.InsertData(
                table: "Tags",
                columns: new[] { "Id", "Created", "CreatedById", "Deleted", "Description", "LastUpdated", "LastUpdatedById", "Name" },
                values: new object[,]
                {
                    { new Guid("0944b29b-2f65-4f92-a0ba-2a7eb0d94496"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5205), new Guid("00000000-0000-0000-0000-000000000001"), false, "Test desc", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5205), new Guid("00000000-0000-0000-0000-000000000001"), "F1" },
                    { new Guid("10c3b5b7-1af1-4fd3-8a44-93ba48cd24dd"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5171), new Guid("00000000-0000-0000-0000-000000000001"), false, "Test desc", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5171), new Guid("00000000-0000-0000-0000-000000000001"), "Sport" },
                    { new Guid("4b6be044-c2ae-4daa-8a05-d75de01ab77e"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5200), new Guid("00000000-0000-0000-0000-000000000001"), false, "Test desc", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5200), new Guid("00000000-0000-0000-0000-000000000001"), "FC Barcelona" },
                    { new Guid("593300cf-b4f8-4b2c-a890-46ba7b40d6ce"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5216), new Guid("00000000-0000-0000-0000-000000000001"), false, "Test desc", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5216), new Guid("00000000-0000-0000-0000-000000000001"), "Politics" },
                    { new Guid("7d7566a3-f8db-4d65-8e71-b6b583e88ef5"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5210), new Guid("00000000-0000-0000-0000-000000000001"), false, "Test desc", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5210), new Guid("00000000-0000-0000-0000-000000000001"), "WEC" },
                    { new Guid("81d7d80b-1a0f-4e46-9bf5-0e6a8d9f3e8a"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5231), new Guid("00000000-0000-0000-0000-000000000001"), false, "Test desc", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5231), new Guid("00000000-0000-0000-0000-000000000001"), "PO" },
                    { new Guid("adf3c020-0b85-4ee7-85ae-1b77628fab33"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5195), new Guid("00000000-0000-0000-0000-000000000001"), false, "Test desc", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5195), new Guid("00000000-0000-0000-0000-000000000001"), "Football" },
                    { new Guid("c597db65-4a3a-4aaa-ad8d-454b62685cd1"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5221), new Guid("00000000-0000-0000-0000-000000000001"), false, "Test desc", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5221), new Guid("00000000-0000-0000-0000-000000000001"), "PiS" }
                });

            migrationBuilder.InsertData(
                table: "Activities",
                columns: new[] { "Id", "Created", "CreatedById", "Deleted", "Description", "LastUpdated", "LastUpdatedById", "Location", "OccurredAt", "PersonId", "Source", "Status", "Type", "Value" },
                values: new object[,]
                {
                    { new Guid("6c1311d9-5344-4a3b-92c1-5c0523b7b9f6"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4536), new Guid("00000000-0000-0000-0000-000000000001"), false, "Można utknąć w eeeee korku", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4536), new Guid("00000000-0000-0000-0000-000000000001"), "Monaco, MC", new DateTime(2010, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("893dfb99-d790-447a-b5f9-4970dd53662b"), "https://www.youtube.com/watch?v=qbYMoKxif6I", "Verified", "Action", "Monaco GP 2010: Robeeeeeeeert Kubica P2 in Quali" },
                    { new Guid("a3cdb608-81cd-4595-acc4-0a9211f9d2f9"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4470), new Guid("00000000-0000-0000-0000-000000000001"), false, "Test description", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4470), new Guid("00000000-0000-0000-0000-000000000001"), "", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("912b3f2e-7311-4141-8134-03088c19cddf"), "Dude, just trust me", "NotVerified", "Quote", "Milik jest słaby" }
                });

            migrationBuilder.InsertData(
                table: "Comment",
                columns: new[] { "Id", "ActivityId", "AllChildrenCount", "Content", "Created", "CreatedById", "Deleted", "DirectChildrenCount", "LastUpdated", "LastUpdatedById", "ParentId", "PersonId", "Status" },
                values: new object[,]
                {
                    { new Guid("220e772b-0423-43f0-8431-349015c0df96"), null, 3, "Bardzo memiczna osoba", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4999), new Guid("00000000-0000-0000-0000-000000000001"), false, 2, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4999), new Guid("00000000-0000-0000-0000-000000000001"), null, new Guid("4672782c-b355-48d5-8a83-44bb34de4289"), 0 },
                    { new Guid("3aa68d08-759d-41a0-8687-4ffc3c14149f"), null, 2, "Najlepszy zawodnik!", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4639), new Guid("00000000-0000-0000-0000-000000000001"), false, 2, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4639), new Guid("00000000-0000-0000-0000-000000000001"), null, new Guid("912b3f2e-7311-4141-8134-03088c19cddf"), 0 },
                    { new Guid("8f3a836b-3d91-4bcc-a970-72173746b133"), null, 0, "Nie lubiem go, bo Andrzej to dziwne imię", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5043), new Guid("00000000-0000-0000-0000-000000000001"), false, 0, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5043), new Guid("00000000-0000-0000-0000-000000000001"), null, new Guid("4672782c-b355-48d5-8a83-44bb34de4289"), 0 },
                    { new Guid("f3447c19-5aa4-4853-81c5-5ffaecbcd282"), null, 0, "Ja tam mu nei ufam", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5030), new Guid("00000000-0000-0000-0000-000000000001"), false, 0, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5030), new Guid("00000000-0000-0000-0000-000000000001"), null, new Guid("4672782c-b355-48d5-8a83-44bb34de4289"), 0 }
                });

            migrationBuilder.InsertData(
                table: "PersonReactions",
                columns: new[] { "Id", "Created", "CreatedById", "Deleted", "LastUpdated", "LastUpdatedById", "PersonId", "ReactionType" },
                values: new object[,]
                {
                    { new Guid("18dbc04b-404d-48ae-bee4-1f1a2e50e744"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5903), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5903), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("912b3f2e-7311-4141-8134-03088c19cddf"), 2 },
                    { new Guid("24cb6c29-8206-4b0f-87c6-1099b62a0423"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5845), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5845), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("912b3f2e-7311-4141-8134-03088c19cddf"), -2 },
                    { new Guid("35656fa3-9b2e-4fe9-8253-9456f949e673"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5894), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5894), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("912b3f2e-7311-4141-8134-03088c19cddf"), 2 },
                    { new Guid("3800db9b-d64e-4305-a91e-40f95513edd5"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5862), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5862), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("912b3f2e-7311-4141-8134-03088c19cddf"), 1 },
                    { new Guid("6f35aefd-e417-4333-988b-048567f64090"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5883), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5883), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("912b3f2e-7311-4141-8134-03088c19cddf"), 2 },
                    { new Guid("7676fe59-5969-4eff-8a9d-4f5d67c8c62b"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5877), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5877), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("912b3f2e-7311-4141-8134-03088c19cddf"), 1 },
                    { new Guid("dacebf1e-a9f2-47b2-a000-9171887638ba"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5868), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5868), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("912b3f2e-7311-4141-8134-03088c19cddf"), -1 },
                    { new Guid("e021cfc5-1666-432a-b113-cb3da5ac4d1a"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5889), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5889), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("912b3f2e-7311-4141-8134-03088c19cddf"), 2 }
                });

            migrationBuilder.InsertData(
                table: "PersonTag",
                columns: new[] { "PersonId", "TagId", "Created", "CreatedById", "LastUpdated", "LastUpdatedById" },
                values: new object[,]
                {
                    { new Guid("4672782c-b355-48d5-8a83-44bb34de4289"), new Guid("c597db65-4a3a-4aaa-ad8d-454b62685cd1"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("6091e4cf-d655-4da3-9211-0fac7d23a7c4"), new Guid("593300cf-b4f8-4b2c-a890-46ba7b40d6ce"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("6091e4cf-d655-4da3-9211-0fac7d23a7c4"), new Guid("81d7d80b-1a0f-4e46-9bf5-0e6a8d9f3e8a"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("893dfb99-d790-447a-b5f9-4970dd53662b"), new Guid("0944b29b-2f65-4f92-a0ba-2a7eb0d94496"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("893dfb99-d790-447a-b5f9-4970dd53662b"), new Guid("10c3b5b7-1af1-4fd3-8a44-93ba48cd24dd"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("893dfb99-d790-447a-b5f9-4970dd53662b"), new Guid("593300cf-b4f8-4b2c-a890-46ba7b40d6ce"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("893dfb99-d790-447a-b5f9-4970dd53662b"), new Guid("7d7566a3-f8db-4d65-8e71-b6b583e88ef5"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("912b3f2e-7311-4141-8134-03088c19cddf"), new Guid("10c3b5b7-1af1-4fd3-8a44-93ba48cd24dd"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("912b3f2e-7311-4141-8134-03088c19cddf"), new Guid("4b6be044-c2ae-4daa-8a05-d75de01ab77e"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("912b3f2e-7311-4141-8134-03088c19cddf"), new Guid("adf3c020-0b85-4ee7-85ae-1b77628fab33"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001") }
                });

            migrationBuilder.InsertData(
                table: "ActivityReactions",
                columns: new[] { "Id", "ActivityId", "Created", "CreatedById", "Deleted", "LastUpdated", "LastUpdatedById", "ReactionType" },
                values: new object[,]
                {
                    { new Guid("72b275a1-ec6e-4413-bd06-76fd1cab935d"), new Guid("a3cdb608-81cd-4595-acc4-0a9211f9d2f9"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(6009), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(6009), new Guid("00000000-0000-0000-0000-000000000001"), -1 },
                    { new Guid("cc99555f-e29f-437d-97fa-2db6987b1072"), new Guid("a3cdb608-81cd-4595-acc4-0a9211f9d2f9"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(6015), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(6015), new Guid("00000000-0000-0000-0000-000000000001"), 1 },
                    { new Guid("f0286c8a-5a3d-40ab-b5a8-3007b80729ca"), new Guid("a3cdb608-81cd-4595-acc4-0a9211f9d2f9"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(6024), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(6024), new Guid("00000000-0000-0000-0000-000000000001"), 2 },
                    { new Guid("f98bf510-aa23-43b2-8229-0b1d01e41552"), new Guid("a3cdb608-81cd-4595-acc4-0a9211f9d2f9"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5991), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5991), new Guid("00000000-0000-0000-0000-000000000001"), 1 }
                });

            migrationBuilder.InsertData(
                table: "ActivityTags",
                columns: new[] { "ActivityId", "TagId", "Created", "CreatedById", "LastUpdated", "LastUpdatedById" },
                values: new object[,]
                {
                    { new Guid("6c1311d9-5344-4a3b-92c1-5c0523b7b9f6"), new Guid("0944b29b-2f65-4f92-a0ba-2a7eb0d94496"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("6c1311d9-5344-4a3b-92c1-5c0523b7b9f6"), new Guid("10c3b5b7-1af1-4fd3-8a44-93ba48cd24dd"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("a3cdb608-81cd-4595-acc4-0a9211f9d2f9"), new Guid("10c3b5b7-1af1-4fd3-8a44-93ba48cd24dd"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("a3cdb608-81cd-4595-acc4-0a9211f9d2f9"), new Guid("adf3c020-0b85-4ee7-85ae-1b77628fab33"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2026, 8, 2, 11, 0, 47, 900, DateTimeKind.Utc).AddTicks(8072), new Guid("00000000-0000-0000-0000-000000000001") }
                });

            migrationBuilder.InsertData(
                table: "Comment",
                columns: new[] { "Id", "ActivityId", "AllChildrenCount", "Content", "Created", "CreatedById", "Deleted", "DirectChildrenCount", "LastUpdated", "LastUpdatedById", "ParentId", "PersonId", "Status" },
                values: new object[,]
                {
                    { new Guid("35ca2191-feb8-4087-92b7-1688a749cefb"), null, 0, "No nie wiem. Milik lepszy!", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4675), new Guid("00000000-0000-0000-0000-000000000001"), false, 0, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4675), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("3aa68d08-759d-41a0-8687-4ffc3c14149f"), null, 0 },
                    { new Guid("474335f9-0f73-4cac-b559-8350cb20208b"), new Guid("a3cdb608-81cd-4595-acc4-0a9211f9d2f9"), 1, "Niefajność", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4976), new Guid("00000000-0000-0000-0000-000000000001"), false, 1, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4976), new Guid("00000000-0000-0000-0000-000000000001"), null, null, 0 },
                    { new Guid("5c257f17-8e77-4e1a-a345-f3591ba8b6a3"), new Guid("a3cdb608-81cd-4595-acc4-0a9211f9d2f9"), 2, "Fajność!", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4688), new Guid("00000000-0000-0000-0000-000000000001"), false, 2, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4688), new Guid("00000000-0000-0000-0000-000000000001"), null, null, 0 },
                    { new Guid("7cc8c1f8-93f9-407e-b541-9c987508e642"), new Guid("6c1311d9-5344-4a3b-92c1-5c0523b7b9f6"), 0, "Lepsza weeeeeersja: https://www.youtube.com/watch?v=vmLonweq6wA", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4993), new Guid("00000000-0000-0000-0000-000000000001"), false, 0, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4993), new Guid("00000000-0000-0000-0000-000000000001"), null, null, 0 },
                    { new Guid("907630ed-ed09-4333-b7e7-3be7d30148d2"), null, 0, "Jest całkiem dobry faktycznie", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4682), new Guid("00000000-0000-0000-0000-000000000001"), false, 0, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4682), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("3aa68d08-759d-41a0-8687-4ffc3c14149f"), null, 0 },
                    { new Guid("a957ab8d-4f17-4f24-9422-ca08bb681a71"), null, 0, "Chyba ty", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5017), new Guid("00000000-0000-0000-0000-000000000001"), false, 0, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5017), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("220e772b-0423-43f0-8431-349015c0df96"), null, 0 },
                    { new Guid("af813f58-b45e-410f-8baf-8354d5992ef4"), null, 0, "Hańba!", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5012), new Guid("00000000-0000-0000-0000-000000000001"), false, 0, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5012), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("220e772b-0423-43f0-8431-349015c0df96"), null, 0 }
                });

            migrationBuilder.InsertData(
                table: "CommentReactions",
                columns: new[] { "Id", "CommentId", "Created", "CreatedById", "Deleted", "LastUpdated", "LastUpdatedById", "ReactionType" },
                values: new object[] { new Guid("b92e4209-c9bf-46fe-99e6-5ea0b93be04d"), new Guid("3aa68d08-759d-41a0-8687-4ffc3c14149f"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(6212), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(6212), new Guid("00000000-0000-0000-0000-000000000001"), 2 });

            migrationBuilder.InsertData(
                table: "Comment",
                columns: new[] { "Id", "ActivityId", "AllChildrenCount", "Content", "Created", "CreatedById", "Deleted", "DirectChildrenCount", "LastUpdated", "LastUpdatedById", "ParentId", "PersonId", "Status" },
                values: new object[,]
                {
                    { new Guid("75b00903-4120-458a-878a-4d6dd8b4f8a7"), null, 0, "Też się zgadzam. Fajność!", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4970), new Guid("00000000-0000-0000-0000-000000000001"), false, 0, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4970), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("5c257f17-8e77-4e1a-a345-f3591ba8b6a3"), null, 0 },
                    { new Guid("a3d42636-ba2c-439d-8c7b-2a9695ebd7f7"), null, 0, "Nie, bo ty", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5024), new Guid("00000000-0000-0000-0000-000000000001"), false, 0, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(5024), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("a957ab8d-4f17-4f24-9422-ca08bb681a71"), null, 0 },
                    { new Guid("f4bc5130-7055-41d0-81df-a0056f3c5bd2"), null, 0, "Nie zgadzam się. Fajność.", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4983), new Guid("00000000-0000-0000-0000-000000000001"), false, 0, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4983), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("474335f9-0f73-4cac-b559-8350cb20208b"), null, 0 },
                    { new Guid("fdb67591-de88-49cd-87d6-149b0ccc5e31"), null, 0, "Zgadza się!", new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4694), new Guid("00000000-0000-0000-0000-000000000001"), false, 0, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(4694), new Guid("00000000-0000-0000-0000-000000000001"), new Guid("5c257f17-8e77-4e1a-a345-f3591ba8b6a3"), null, 0 }
                });

            migrationBuilder.InsertData(
                table: "CommentReactions",
                columns: new[] { "Id", "CommentId", "Created", "CreatedById", "Deleted", "LastUpdated", "LastUpdatedById", "ReactionType" },
                values: new object[,]
                {
                    { new Guid("78ba2ed9-bc69-48b4-b8a9-5f15dc539b57"), new Guid("5c257f17-8e77-4e1a-a345-f3591ba8b6a3"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(6233), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(6233), new Guid("00000000-0000-0000-0000-000000000001"), 2 },
                    { new Guid("e9c08d7e-a915-4a9a-a133-bf6094539c5d"), new Guid("5c257f17-8e77-4e1a-a345-f3591ba8b6a3"), new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(6227), new Guid("00000000-0000-0000-0000-000000000001"), false, new DateTime(2026, 8, 2, 11, 0, 48, 170, DateTimeKind.Utc).AddTicks(6227), new Guid("00000000-0000-0000-0000-000000000001"), 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Activities_CreatedById",
                table: "Activities",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_LastUpdatedById",
                table: "Activities",
                column: "LastUpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_PersonId",
                table: "Activities",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReactions_ActivityId",
                table: "ActivityReactions",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReactions_CreatedById",
                table: "ActivityReactions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReactions_LastUpdatedById",
                table: "ActivityReactions",
                column: "LastUpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityTags_CreatedById",
                table: "ActivityTags",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityTags_LastUpdatedById",
                table: "ActivityTags",
                column: "LastUpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityTags_TagId",
                table: "ActivityTags",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_ActivityId",
                table: "Comment",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_CreatedById",
                table: "Comment",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_LastUpdatedById",
                table: "Comment",
                column: "LastUpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_ParentId",
                table: "Comment",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_PersonId",
                table: "Comment",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_CommentReactions_CommentId",
                table: "CommentReactions",
                column: "CommentId");

            migrationBuilder.CreateIndex(
                name: "IX_CommentReactions_CreatedById",
                table: "CommentReactions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CommentReactions_LastUpdatedById",
                table: "CommentReactions",
                column: "LastUpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DomainUsers_CreatedById",
                table: "DomainUsers",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DomainUsers_LastUpdatedById",
                table: "DomainUsers",
                column: "LastUpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DomainUsers_Username",
                table: "DomainUsers",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonReactions_CreatedById",
                table: "PersonReactions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PersonReactions_LastUpdatedById",
                table: "PersonReactions",
                column: "LastUpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PersonReactions_PersonId",
                table: "PersonReactions",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Persons_CreatedById",
                table: "Persons",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Persons_LastUpdatedById",
                table: "Persons",
                column: "LastUpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PersonTag_CreatedById",
                table: "PersonTag",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PersonTag_LastUpdatedById",
                table: "PersonTag",
                column: "LastUpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PersonTag_TagId",
                table: "PersonTag",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_Tags_CreatedById",
                table: "Tags",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Tags_LastUpdatedById",
                table: "Tags",
                column: "LastUpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Tags_Name",
                table: "Tags",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserFavoriteTags_User1Id",
                table: "UserFavoriteTags",
                column: "User1Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserRecentlyBrowsedTags_UserId",
                table: "UserRecentlyBrowsedTags",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivityReactions");

            migrationBuilder.DropTable(
                name: "ActivityTags");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "CommentReactions");

            migrationBuilder.DropTable(
                name: "PersonReactions");

            migrationBuilder.DropTable(
                name: "PersonTag");

            migrationBuilder.DropTable(
                name: "UserFavoriteTags");

            migrationBuilder.DropTable(
                name: "UserRecentlyBrowsedTags");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Comment");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropTable(
                name: "Activities");

            migrationBuilder.DropTable(
                name: "Persons");

            migrationBuilder.DropTable(
                name: "DomainUsers");

            migrationBuilder.DropTable(
                name: "AspNetUsers");
        }
    }
}
