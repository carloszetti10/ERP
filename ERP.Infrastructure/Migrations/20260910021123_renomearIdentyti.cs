using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class renomearIdentyti : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EventosSeguranca_Usuarios_UsuarioId",
                table: "EventosSeguranca");

            migrationBuilder.DropForeignKey(
                name: "FK_Funcionario_Usuarios_UsuarioId",
                table: "Funcionario");

            migrationBuilder.DropForeignKey(
                name: "FK_PerfilClaims_Perfis_RoleId",
                table: "PerfilClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_Sessoes_Usuarios_UsuarioId",
                table: "Sessoes");

            migrationBuilder.DropForeignKey(
                name: "FK_TentativasLogin_Usuarios_UsuarioId",
                table: "TentativasLogin");

            migrationBuilder.DropForeignKey(
                name: "FK_UsuarioClaims_Usuarios_UserId",
                table: "UsuarioClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_UsuarioLogins_Usuarios_UserId",
                table: "UsuarioLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_UsuarioPerfis_Perfis_RoleId",
                table: "UsuarioPerfis");

            migrationBuilder.DropForeignKey(
                name: "FK_UsuarioPerfis_Usuarios_UserId",
                table: "UsuarioPerfis");

            migrationBuilder.DropForeignKey(
                name: "FK_UsuarioTokens_Usuarios_UserId",
                table: "UsuarioTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsuarioTokens",
                table: "UsuarioTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Usuarios",
                table: "Usuarios");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsuarioPerfis",
                table: "UsuarioPerfis");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsuarioLogins",
                table: "UsuarioLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsuarioClaims",
                table: "UsuarioClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Perfis",
                table: "Perfis");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PerfilClaims",
                table: "PerfilClaims");

            migrationBuilder.RenameTable(
                name: "UsuarioTokens",
                newName: "IUsuarioTokens");

            migrationBuilder.RenameTable(
                name: "Usuarios",
                newName: "IUsuarios");

            migrationBuilder.RenameTable(
                name: "UsuarioPerfis",
                newName: "IUsuarioPerfis");

            migrationBuilder.RenameTable(
                name: "UsuarioLogins",
                newName: "IUsuarioLogins");

            migrationBuilder.RenameTable(
                name: "UsuarioClaims",
                newName: "IUsuarioClaims");

            migrationBuilder.RenameTable(
                name: "Perfis",
                newName: "IPerfis");

            migrationBuilder.RenameTable(
                name: "PerfilClaims",
                newName: "IPerfilClaims");

            migrationBuilder.RenameIndex(
                name: "IX_UsuarioPerfis_RoleId",
                table: "IUsuarioPerfis",
                newName: "IX_IUsuarioPerfis_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_UsuarioLogins_UserId",
                table: "IUsuarioLogins",
                newName: "IX_IUsuarioLogins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UsuarioClaims_UserId",
                table: "IUsuarioClaims",
                newName: "IX_IUsuarioClaims_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_PerfilClaims_RoleId",
                table: "IPerfilClaims",
                newName: "IX_IPerfilClaims_RoleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IUsuarioTokens",
                table: "IUsuarioTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_IUsuarios",
                table: "IUsuarios",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IUsuarioPerfis",
                table: "IUsuarioPerfis",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_IUsuarioLogins",
                table: "IUsuarioLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_IUsuarioClaims",
                table: "IUsuarioClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IPerfis",
                table: "IPerfis",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IPerfilClaims",
                table: "IPerfilClaims",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EventosSeguranca_IUsuarios_UsuarioId",
                table: "EventosSeguranca",
                column: "UsuarioId",
                principalTable: "IUsuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Funcionario_IUsuarios_UsuarioId",
                table: "Funcionario",
                column: "UsuarioId",
                principalTable: "IUsuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_IPerfilClaims_IPerfis_RoleId",
                table: "IPerfilClaims",
                column: "RoleId",
                principalTable: "IPerfis",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IUsuarioClaims_IUsuarios_UserId",
                table: "IUsuarioClaims",
                column: "UserId",
                principalTable: "IUsuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IUsuarioLogins_IUsuarios_UserId",
                table: "IUsuarioLogins",
                column: "UserId",
                principalTable: "IUsuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IUsuarioPerfis_IPerfis_RoleId",
                table: "IUsuarioPerfis",
                column: "RoleId",
                principalTable: "IPerfis",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IUsuarioPerfis_IUsuarios_UserId",
                table: "IUsuarioPerfis",
                column: "UserId",
                principalTable: "IUsuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IUsuarioTokens_IUsuarios_UserId",
                table: "IUsuarioTokens",
                column: "UserId",
                principalTable: "IUsuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Sessoes_IUsuarios_UsuarioId",
                table: "Sessoes",
                column: "UsuarioId",
                principalTable: "IUsuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TentativasLogin_IUsuarios_UsuarioId",
                table: "TentativasLogin",
                column: "UsuarioId",
                principalTable: "IUsuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EventosSeguranca_IUsuarios_UsuarioId",
                table: "EventosSeguranca");

            migrationBuilder.DropForeignKey(
                name: "FK_Funcionario_IUsuarios_UsuarioId",
                table: "Funcionario");

            migrationBuilder.DropForeignKey(
                name: "FK_IPerfilClaims_IPerfis_RoleId",
                table: "IPerfilClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_IUsuarioClaims_IUsuarios_UserId",
                table: "IUsuarioClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_IUsuarioLogins_IUsuarios_UserId",
                table: "IUsuarioLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_IUsuarioPerfis_IPerfis_RoleId",
                table: "IUsuarioPerfis");

            migrationBuilder.DropForeignKey(
                name: "FK_IUsuarioPerfis_IUsuarios_UserId",
                table: "IUsuarioPerfis");

            migrationBuilder.DropForeignKey(
                name: "FK_IUsuarioTokens_IUsuarios_UserId",
                table: "IUsuarioTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_Sessoes_IUsuarios_UsuarioId",
                table: "Sessoes");

            migrationBuilder.DropForeignKey(
                name: "FK_TentativasLogin_IUsuarios_UsuarioId",
                table: "TentativasLogin");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IUsuarioTokens",
                table: "IUsuarioTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IUsuarios",
                table: "IUsuarios");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IUsuarioPerfis",
                table: "IUsuarioPerfis");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IUsuarioLogins",
                table: "IUsuarioLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IUsuarioClaims",
                table: "IUsuarioClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IPerfis",
                table: "IPerfis");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IPerfilClaims",
                table: "IPerfilClaims");

            migrationBuilder.RenameTable(
                name: "IUsuarioTokens",
                newName: "UsuarioTokens");

            migrationBuilder.RenameTable(
                name: "IUsuarios",
                newName: "Usuarios");

            migrationBuilder.RenameTable(
                name: "IUsuarioPerfis",
                newName: "UsuarioPerfis");

            migrationBuilder.RenameTable(
                name: "IUsuarioLogins",
                newName: "UsuarioLogins");

            migrationBuilder.RenameTable(
                name: "IUsuarioClaims",
                newName: "UsuarioClaims");

            migrationBuilder.RenameTable(
                name: "IPerfis",
                newName: "Perfis");

            migrationBuilder.RenameTable(
                name: "IPerfilClaims",
                newName: "PerfilClaims");

            migrationBuilder.RenameIndex(
                name: "IX_IUsuarioPerfis_RoleId",
                table: "UsuarioPerfis",
                newName: "IX_UsuarioPerfis_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_IUsuarioLogins_UserId",
                table: "UsuarioLogins",
                newName: "IX_UsuarioLogins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_IUsuarioClaims_UserId",
                table: "UsuarioClaims",
                newName: "IX_UsuarioClaims_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_IPerfilClaims_RoleId",
                table: "PerfilClaims",
                newName: "IX_PerfilClaims_RoleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsuarioTokens",
                table: "UsuarioTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Usuarios",
                table: "Usuarios",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsuarioPerfis",
                table: "UsuarioPerfis",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsuarioLogins",
                table: "UsuarioLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsuarioClaims",
                table: "UsuarioClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Perfis",
                table: "Perfis",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PerfilClaims",
                table: "PerfilClaims",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EventosSeguranca_Usuarios_UsuarioId",
                table: "EventosSeguranca",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Funcionario_Usuarios_UsuarioId",
                table: "Funcionario",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PerfilClaims_Perfis_RoleId",
                table: "PerfilClaims",
                column: "RoleId",
                principalTable: "Perfis",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Sessoes_Usuarios_UsuarioId",
                table: "Sessoes",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TentativasLogin_Usuarios_UsuarioId",
                table: "TentativasLogin",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_UsuarioClaims_Usuarios_UserId",
                table: "UsuarioClaims",
                column: "UserId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsuarioLogins_Usuarios_UserId",
                table: "UsuarioLogins",
                column: "UserId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsuarioPerfis_Perfis_RoleId",
                table: "UsuarioPerfis",
                column: "RoleId",
                principalTable: "Perfis",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsuarioPerfis_Usuarios_UserId",
                table: "UsuarioPerfis",
                column: "UserId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsuarioTokens_Usuarios_UserId",
                table: "UsuarioTokens",
                column: "UserId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
