// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IniaAi.Migrations.PostgreSql.UserData
{
    /// <inheritdoc />
    public partial class AgentConversationSubjectIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AgentConversations_OrganizationId_Purpose_SubjectId",
                schema: "UserData",
                table: "AgentConversations",
                columns: new[] { "OrganizationId", "Purpose", "SubjectId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AgentConversations_OrganizationId_Purpose_SubjectId",
                schema: "UserData",
                table: "AgentConversations");
        }
    }
}
