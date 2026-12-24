using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WebAppDb.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "communication_protocols",
                columns: table => new
                {
                    CommunicationProtocolId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProtocolName = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommunicationProtocols", x => x.CommunicationProtocolId);
                });

            migrationBuilder.CreateTable(
                name: "datatypes",
                columns: table => new
                {
                    DataTypeId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Metadata = table.Column<string>(type: "text", nullable: true),
                    Schema = table.Column<string>(type: "json", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Datatypes", x => x.DataTypeId);
                });

            migrationBuilder.CreateTable(
                name: "experiments",
                columns: table => new
                {
                    ExperimentId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Metadata = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Experiments", x => x.ExperimentId);
                });

            migrationBuilder.CreateTable(
                name: "metadata_parameters",
                columns: table => new
                {
                    MetadataParameterId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MetadataParameters", x => x.MetadataParameterId);
                });

            migrationBuilder.CreateTable(
                name: "processings",
                columns: table => new
                {
                    ProcessingId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Metadata = table.Column<string>(type: "text", nullable: false),
                    StartTimeBorder = table.Column<DateTimeOffset>(type: "time with time zone", nullable: false),
                    EndTimeBorder = table.Column<DateTimeOffset>(type: "time with time zone", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Processings", x => x.ProcessingId);
                });

            migrationBuilder.CreateTable(
                name: "storage_files",
                columns: table => new
                {
                    StorageFileId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    URI = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StorageFiles", x => x.StorageFileId);
                });

            migrationBuilder.CreateTable(
                name: "tags",
                columns: table => new
                {
                    TagId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Value = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.TagId);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Surname = table.Column<string>(type: "text", nullable: false),
                    Forename = table.Column<string>(type: "text", nullable: false),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<int>(type: "integer", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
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
                name: "sensors",
                columns: table => new
                {
                    SensorId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Metadata = table.Column<string>(type: "text", nullable: false),
                    DataTypeId = table.Column<int>(type: "integer", nullable: false),
                    CommunicationProtocolId = table.Column<int>(type: "integer", nullable: false),
                    IpAddress = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Port = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sensors", x => x.SensorId);
                    table.ForeignKey(
                        name: "FK_Sensor_CommunicationProtocolId_CommunicationProtocol",
                        column: x => x.CommunicationProtocolId,
                        principalTable: "communication_protocols",
                        principalColumn: "CommunicationProtocolId");
                    table.ForeignKey(
                        name: "FK_Sensor_DataTypeId_Datatype",
                        column: x => x.DataTypeId,
                        principalTable: "datatypes",
                        principalColumn: "DataTypeId");
                });

            migrationBuilder.CreateTable(
                name: "tests",
                columns: table => new
                {
                    TestId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Metadata = table.Column<string>(type: "text", nullable: false),
                    StartedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    EndedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ExperimentId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tests", x => x.TestId);
                    table.ForeignKey(
                        name: "FK_Test_ExperimentId_Experiment",
                        column: x => x.ExperimentId,
                        principalTable: "experiments",
                        principalColumn: "ExperimentId");
                });

            migrationBuilder.CreateTable(
                name: "experiment_params",
                columns: table => new
                {
                    ExperimentParamId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ExperimentId = table.Column<int>(type: "integer", nullable: false),
                    MetadataParameterId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperimentParams", x => x.ExperimentParamId);
                    table.ForeignKey(
                        name: "FK_ExperimentParam_ExperimentId_Experiment",
                        column: x => x.ExperimentId,
                        principalTable: "experiments",
                        principalColumn: "ExperimentId");
                    table.ForeignKey(
                        name: "FK_ExperimentParam_MetadataParameterId_MetadataParameter",
                        column: x => x.MetadataParameterId,
                        principalTable: "metadata_parameters",
                        principalColumn: "MetadataParameterId");
                });

            migrationBuilder.CreateTable(
                name: "processed_data",
                columns: table => new
                {
                    ProcessedDataId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProcessingId = table.Column<int>(type: "integer", nullable: false),
                    StorageFileId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_processed_data", x => x.ProcessedDataId);
                    table.ForeignKey(
                        name: "FK_ProcessedData_ProcessingsId_Processing",
                        column: x => x.ProcessingId,
                        principalTable: "processings",
                        principalColumn: "ProcessingId");
                    table.ForeignKey(
                        name: "FK_ProcessedData_StorageFileId_StorageFile",
                        column: x => x.StorageFileId,
                        principalTable: "storage_files",
                        principalColumn: "StorageFileId");
                });

            migrationBuilder.CreateTable(
                name: "experiment_tags",
                columns: table => new
                {
                    ExperimentTagId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ExperimentId = table.Column<int>(type: "integer", nullable: false),
                    TagId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperimentTags", x => x.ExperimentTagId);
                    table.ForeignKey(
                        name: "FK_ExperimentTag_ExperimentId_Experiment",
                        column: x => x.ExperimentId,
                        principalTable: "experiments",
                        principalColumn: "ExperimentId");
                    table.ForeignKey(
                        name: "FK_ExperimentTag_TadId_Tag",
                        column: x => x.TagId,
                        principalTable: "tags",
                        principalColumn: "TagId");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    RoleId = table.Column<int>(type: "integer", nullable: false)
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
                        name: "FK_AspNetUserRoles_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_experiments",
                columns: table => new
                {
                    UserExperimentsId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ExperimentId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_experiments", x => x.UserExperimentsId);
                    table.ForeignKey(
                        name: "FK_User_Experiments_ExperimentId",
                        column: x => x.ExperimentId,
                        principalTable: "experiments",
                        principalColumn: "ExperimentId");
                    table.ForeignKey(
                        name: "FK_User_Experiments_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "experiment_sensors",
                columns: table => new
                {
                    ExperimentSensorId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ExperimentId = table.Column<int>(type: "integer", nullable: false),
                    SensorId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperimentSensors", x => x.ExperimentSensorId);
                    table.ForeignKey(
                        name: "FK_ExperimentSensor_ExperimentId_Experiment",
                        column: x => x.ExperimentId,
                        principalTable: "experiments",
                        principalColumn: "ExperimentId");
                    table.ForeignKey(
                        name: "FK_ExperimentSensor_SensorId_Sensor",
                        column: x => x.SensorId,
                        principalTable: "sensors",
                        principalColumn: "SensorId");
                });

            migrationBuilder.CreateTable(
                name: "processing_sensors",
                columns: table => new
                {
                    ProcessingSensorId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProcessingId = table.Column<int>(type: "integer", nullable: false),
                    SensorId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessingsSensors", x => x.ProcessingSensorId);
                    table.ForeignKey(
                        name: "FK_ProcessingSensor_ProcessingId_Processing",
                        column: x => x.ProcessingId,
                        principalTable: "processings",
                        principalColumn: "ProcessingId");
                    table.ForeignKey(
                        name: "FK_ProcessingSensor_SensorId_Sensor",
                        column: x => x.SensorId,
                        principalTable: "sensors",
                        principalColumn: "SensorId");
                });

            migrationBuilder.CreateTable(
                name: "processing_tests",
                columns: table => new
                {
                    ProcessingTestId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProcessingId = table.Column<int>(type: "integer", nullable: false),
                    TestId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessingTests", x => x.ProcessingTestId);
                    table.ForeignKey(
                        name: "FK_ProcessingTest_ProcessingId_Processing",
                        column: x => x.ProcessingId,
                        principalTable: "processings",
                        principalColumn: "ProcessingId");
                    table.ForeignKey(
                        name: "FK_ProcessingTest_TestId_Test",
                        column: x => x.TestId,
                        principalTable: "tests",
                        principalColumn: "TestId");
                });

            migrationBuilder.CreateTable(
                name: "test_params",
                columns: table => new
                {
                    TestParamId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TestId = table.Column<int>(type: "integer", nullable: false),
                    MetadataParameterId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestParams", x => x.TestParamId);
                    table.ForeignKey(
                        name: "FK_TestParam_MetadataParameterId_MetadataParameter",
                        column: x => x.MetadataParameterId,
                        principalTable: "metadata_parameters",
                        principalColumn: "MetadataParameterId");
                    table.ForeignKey(
                        name: "FK_TestParam_TestId_Test",
                        column: x => x.TestId,
                        principalTable: "tests",
                        principalColumn: "TestId");
                });

            migrationBuilder.CreateTable(
                name: "test_storage_files",
                columns: table => new
                {
                    TestStorageFileId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StorageFileId = table.Column<int>(type: "integer", nullable: false),
                    TestId = table.Column<int>(type: "integer", nullable: false),
                    IsInput = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestStorageFiles", x => x.TestStorageFileId);
                    table.ForeignKey(
                        name: "FK_TestStorageFile_StorageFileId_StorageFile",
                        column: x => x.StorageFileId,
                        principalTable: "storage_files",
                        principalColumn: "StorageFileId");
                    table.ForeignKey(
                        name: "FK_TestStorageFile_TestId_Test",
                        column: x => x.TestId,
                        principalTable: "tests",
                        principalColumn: "TestId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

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
                name: "IX_experiment_params_ExperimentId",
                table: "experiment_params",
                column: "ExperimentId");

            migrationBuilder.CreateIndex(
                name: "IX_experiment_params_MetadataParameterId",
                table: "experiment_params",
                column: "MetadataParameterId");

            migrationBuilder.CreateIndex(
                name: "IX_experiment_sensors_ExperimentId",
                table: "experiment_sensors",
                column: "ExperimentId");

            migrationBuilder.CreateIndex(
                name: "IX_experiment_sensors_SensorId",
                table: "experiment_sensors",
                column: "SensorId");

            migrationBuilder.CreateIndex(
                name: "IX_experiment_tags_ExperimentId",
                table: "experiment_tags",
                column: "ExperimentId");

            migrationBuilder.CreateIndex(
                name: "IX_experiment_tags_TagId",
                table: "experiment_tags",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "constraint_unique_experiment_name",
                table: "experiments",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_processed_data_ProcessingId",
                table: "processed_data",
                column: "ProcessingId");

            migrationBuilder.CreateIndex(
                name: "IX_processed_data_StorageFileId",
                table: "processed_data",
                column: "StorageFileId");

            migrationBuilder.CreateIndex(
                name: "IX_processing_sensors_ProcessingId",
                table: "processing_sensors",
                column: "ProcessingId");

            migrationBuilder.CreateIndex(
                name: "IX_processing_sensors_SensorId",
                table: "processing_sensors",
                column: "SensorId");

            migrationBuilder.CreateIndex(
                name: "IX_processing_tests_ProcessingId",
                table: "processing_tests",
                column: "ProcessingId");

            migrationBuilder.CreateIndex(
                name: "IX_processing_tests_TestId",
                table: "processing_tests",
                column: "TestId");

            migrationBuilder.CreateIndex(
                name: "constraint_unique_processing_name",
                table: "processings",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sensors_CommunicationProtocolId",
                table: "sensors",
                column: "CommunicationProtocolId");

            migrationBuilder.CreateIndex(
                name: "IX_sensors_DataTypeId",
                table: "sensors",
                column: "DataTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_test_params_MetadataParameterId",
                table: "test_params",
                column: "MetadataParameterId");

            migrationBuilder.CreateIndex(
                name: "IX_test_params_TestId",
                table: "test_params",
                column: "TestId");

            migrationBuilder.CreateIndex(
                name: "IX_test_storage_files_StorageFileId",
                table: "test_storage_files",
                column: "StorageFileId");

            migrationBuilder.CreateIndex(
                name: "IX_test_storage_files_TestId",
                table: "test_storage_files",
                column: "TestId");

            migrationBuilder.CreateIndex(
                name: "constraint_unique_test_name",
                table: "tests",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tests_ExperimentId",
                table: "tests",
                column: "ExperimentId");

            migrationBuilder.CreateIndex(
                name: "IX_user_experiments_ExperimentId",
                table: "user_experiments",
                column: "ExperimentId");

            migrationBuilder.CreateIndex(
                name: "IX_user_experiments_UserId",
                table: "user_experiments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "users",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "users",
                column: "NormalizedUserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                name: "experiment_params");

            migrationBuilder.DropTable(
                name: "experiment_sensors");

            migrationBuilder.DropTable(
                name: "experiment_tags");

            migrationBuilder.DropTable(
                name: "processed_data");

            migrationBuilder.DropTable(
                name: "processing_sensors");

            migrationBuilder.DropTable(
                name: "processing_tests");

            migrationBuilder.DropTable(
                name: "test_params");

            migrationBuilder.DropTable(
                name: "test_storage_files");

            migrationBuilder.DropTable(
                name: "user_experiments");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "tags");

            migrationBuilder.DropTable(
                name: "sensors");

            migrationBuilder.DropTable(
                name: "processings");

            migrationBuilder.DropTable(
                name: "metadata_parameters");

            migrationBuilder.DropTable(
                name: "storage_files");

            migrationBuilder.DropTable(
                name: "tests");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "communication_protocols");

            migrationBuilder.DropTable(
                name: "datatypes");

            migrationBuilder.DropTable(
                name: "experiments");
        }
    }
}
