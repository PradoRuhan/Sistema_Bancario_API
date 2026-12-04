using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sistema_Bancario_API.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "clientes",
                columns: table => new
                {
                    cliente_id = table.Column<ulong>(type: "bigint unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cpf = table.Column<string>(type: "char(11)", maxLength: 11, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    telefone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_cadastro = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ativo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clientes", x => x.cliente_id);
                    table.CheckConstraint("chk_clientes_cpf", "CHAR_LENGTH(cpf) = 11");
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "tipos_conta",
                columns: table => new
                {
                    tipo_conta_id = table.Column<ushort>(type: "smallint unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    codigo = table.Column<string>(type: "varchar(25)", maxLength: 25, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nome = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    descricao = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tarifa_saque = table.Column<decimal>(type: "decimal(10,2)", nullable: false, defaultValue: 0.00m),
                    taxa_rendimento_mensal = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValue: 0.00m),
                    limite_especial_padrao = table.Column<decimal>(type: "decimal(15,2)", nullable: false, defaultValue: 0.00m)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tipos_conta", x => x.tipo_conta_id);
                    table.CheckConstraint("chk_tipos_conta_limite", "limite_especial_padrao >= 0");
                    table.CheckConstraint("chk_tipos_conta_rendimento", "taxa_rendimento_mensal >= 0");
                    table.CheckConstraint("chk_tipos_conta_tarifa", "tarifa_saque >= 0");
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "contas_bancarias",
                columns: table => new
                {
                    conta_id = table.Column<ulong>(type: "bigint unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    numero_conta = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cliente_id = table.Column<ulong>(type: "bigint unsigned", nullable: false),
                    tipo_conta_id = table.Column<ushort>(type: "smallint unsigned", nullable: false),
                    saldo = table.Column<decimal>(type: "decimal(15,2)", nullable: false, defaultValue: 0.00m),
                    limite_especial = table.Column<decimal>(type: "decimal(15,2)", nullable: false, defaultValue: 0.00m),
                    status = table.Column<string>(type: "enum('ATIVA','BLOQUEADA','ENCERRADA')", nullable: false, defaultValue: "ATIVA", collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_abertura = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contas_bancarias", x => x.conta_id);
                    table.CheckConstraint("chk_contas_limite", "limite_especial >= 0");
                    table.CheckConstraint("chk_contas_saldo_limite", "saldo >= -limite_especial");
                    table.ForeignKey(
                        name: "fk_contas_cliente",
                        column: x => x.cliente_id,
                        principalTable: "clientes",
                        principalColumn: "cliente_id",
                        onUpdate: ReferentialAction.Cascade,
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_contas_tipo",
                        column: x => x.tipo_conta_id,
                        principalTable: "tipos_conta",
                        principalColumn: "tipo_conta_id",
                        onUpdate: ReferentialAction.Cascade,
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "emprestimos",
                columns: table => new
                {
                    emprestimo_id = table.Column<ulong>(type: "bigint unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    conta_id = table.Column<ulong>(type: "bigint unsigned", nullable: false),
                    valor_solicitado = table.Column<decimal>(type: "decimal(15,2)", nullable: false),
                    taxa_juros_mensal = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValue: 0.00m),
                    quantidade_parcelas = table.Column<ushort>(type: "smallint unsigned", nullable: false),
                    status = table.Column<string>(type: "enum('SOLICITADO','APROVADO','REPROVADO','QUITADO')", nullable: false, defaultValue: "SOLICITADO", collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_solicitacao = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    data_aprovacao = table.Column<DateTime>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_emprestimos", x => x.emprestimo_id);
                    table.CheckConstraint("chk_emprestimos_juros", "taxa_juros_mensal >= 0");
                    table.CheckConstraint("chk_emprestimos_parcelas", "quantidade_parcelas > 0");
                    table.CheckConstraint("chk_emprestimos_valor", "valor_solicitado > 0");
                    table.ForeignKey(
                        name: "fk_emprestimos_conta",
                        column: x => x.conta_id,
                        principalTable: "contas_bancarias",
                        principalColumn: "conta_id",
                        onUpdate: ReferentialAction.Cascade,
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "movimentacoes",
                columns: table => new
                {
                    movimentacao_id = table.Column<ulong>(type: "bigint unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    conta_id = table.Column<ulong>(type: "bigint unsigned", nullable: false),
                    tipo = table.Column<string>(type: "enum('DEPOSITO','SAQUE','TRANSFERENCIA_ENTRADA','TRANSFERENCIA_SAIDA','RENDIMENTO','TARIFA','PAGAMENTO_EMPRESTIMO')", nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    valor = table.Column<decimal>(type: "decimal(15,2)", nullable: false),
                    saldo_apos = table.Column<decimal>(type: "decimal(15,2)", nullable: true),
                    descricao = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_movimentacao = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_movimentacoes", x => x.movimentacao_id);
                    table.CheckConstraint("chk_movimentacoes_valor", "valor > 0");
                    table.ForeignKey(
                        name: "fk_movimentacoes_conta",
                        column: x => x.conta_id,
                        principalTable: "contas_bancarias",
                        principalColumn: "conta_id",
                        onUpdate: ReferentialAction.Cascade,
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "transferencias",
                columns: table => new
                {
                    transferencia_id = table.Column<ulong>(type: "bigint unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    conta_origem_id = table.Column<ulong>(type: "bigint unsigned", nullable: false),
                    conta_destino_id = table.Column<ulong>(type: "bigint unsigned", nullable: false),
                    valor = table.Column<decimal>(type: "decimal(15,2)", nullable: false),
                    status = table.Column<string>(type: "enum('PENDENTE','CONCLUIDA','CANCELADA')", nullable: false, defaultValue: "PENDENTE", collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    descricao = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_transferencia = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transferencias", x => x.transferencia_id);
                    table.CheckConstraint("chk_transferencias_contas_diferentes", "conta_origem_id <> conta_destino_id");
                    table.CheckConstraint("chk_transferencias_valor", "valor > 0");
                    table.ForeignKey(
                        name: "fk_transferencias_destino",
                        column: x => x.conta_destino_id,
                        principalTable: "contas_bancarias",
                        principalColumn: "conta_id",
                        onUpdate: ReferentialAction.Cascade,
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_transferencias_origem",
                        column: x => x.conta_origem_id,
                        principalTable: "contas_bancarias",
                        principalColumn: "conta_id",
                        onUpdate: ReferentialAction.Restrict,
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateIndex(
                name: "uq_clientes_cpf",
                table: "clientes",
                column: "cpf",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_clientes_email",
                table: "clientes",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_contas_cliente",
                table: "contas_bancarias",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "idx_contas_tipo",
                table: "contas_bancarias",
                column: "tipo_conta_id");

            migrationBuilder.CreateIndex(
                name: "uq_contas_numero",
                table: "contas_bancarias",
                column: "numero_conta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_emprestimos_conta",
                table: "emprestimos",
                column: "conta_id");

            migrationBuilder.CreateIndex(
                name: "idx_movimentacoes_conta_data",
                table: "movimentacoes",
                columns: new[] { "conta_id", "data_movimentacao" });

            migrationBuilder.CreateIndex(
                name: "uq_tipos_conta_codigo",
                table: "tipos_conta",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_transferencias_destino",
                table: "transferencias",
                column: "conta_destino_id");

            migrationBuilder.CreateIndex(
                name: "idx_transferencias_origem",
                table: "transferencias",
                column: "conta_origem_id");

            // Criação da view de resumo das contas bancárias
            migrationBuilder.Sql(@"
            CREATE VIEW vw_resumo_contas AS
            SELECT
                cb.conta_id,
                cb.numero_conta,
                c.cliente_id,
                c.nome AS nome_titular,
                tc.codigo AS codigo_tipo_conta,
                tc.nome AS tipo_conta,
                cb.saldo,
                cb.limite_especial,
                cb.status,
                cb.data_abertura
            FROM contas_bancarias cb
            INNER JOIN clientes c
                ON c.cliente_id = cb.cliente_id
            INNER JOIN tipos_conta tc
                ON tc.tipo_conta_id = cb.tipo_conta_id;
        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
               "DROP VIEW IF EXISTS vw_resumo_contas;");

            migrationBuilder.DropTable(
                name: "emprestimos");

            migrationBuilder.DropTable(
                name: "movimentacoes");

            migrationBuilder.DropTable(
                name: "transferencias");

            migrationBuilder.DropTable(
                name: "contas_bancarias");

            migrationBuilder.DropTable(
                name: "clientes");

            migrationBuilder.DropTable(
                name: "tipos_conta");
        }
    }
}
