CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;
ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `clientes` (
    `cliente_id` bigint unsigned NOT NULL AUTO_INCREMENT,
    `nome` varchar(120) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
    `cpf` char(11) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
    `email` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL,
    `telefone` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL,
    `data_cadastro` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `ativo` tinyint(1) NOT NULL DEFAULT TRUE,
    CONSTRAINT `PK_clientes` PRIMARY KEY (`cliente_id`),
    CONSTRAINT `chk_clientes_cpf` CHECK (CHAR_LENGTH(cpf) = 11)
) CHARACTER SET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `tipos_conta` (
    `tipo_conta_id` smallint unsigned NOT NULL AUTO_INCREMENT,
    `codigo` varchar(25) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
    `nome` varchar(60) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
    `descricao` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL,
    `tarifa_saque` decimal(10,2) NOT NULL DEFAULT 0.0,
    `taxa_rendimento_mensal` decimal(5,2) NOT NULL DEFAULT 0.0,
    `limite_especial_padrao` decimal(15,2) NOT NULL DEFAULT 0.0,
    CONSTRAINT `PK_tipos_conta` PRIMARY KEY (`tipo_conta_id`),
    CONSTRAINT `chk_tipos_conta_limite` CHECK (limite_especial_padrao >= 0),
    CONSTRAINT `chk_tipos_conta_rendimento` CHECK (taxa_rendimento_mensal >= 0),
    CONSTRAINT `chk_tipos_conta_tarifa` CHECK (tarifa_saque >= 0)
) CHARACTER SET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `contas_bancarias` (
    `conta_id` bigint unsigned NOT NULL AUTO_INCREMENT,
    `numero_conta` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
    `cliente_id` bigint unsigned NOT NULL,
    `tipo_conta_id` smallint unsigned NOT NULL,
    `saldo` decimal(15,2) NOT NULL DEFAULT 0.0,
    `limite_especial` decimal(15,2) NOT NULL DEFAULT 0.0,
    `status` enum('ATIVA','BLOQUEADA','ENCERRADA') CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL DEFAULT 'ATIVA',
    `data_abertura` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT `PK_contas_bancarias` PRIMARY KEY (`conta_id`),
    CONSTRAINT `chk_contas_limite` CHECK (limite_especial >= 0),
    CONSTRAINT `chk_contas_saldo_limite` CHECK (saldo >= -limite_especial),
    CONSTRAINT `fk_contas_cliente` FOREIGN KEY (`cliente_id`) REFERENCES `clientes` (`cliente_id`) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT `fk_contas_tipo` FOREIGN KEY (`tipo_conta_id`) REFERENCES `tipos_conta` (`tipo_conta_id`) ON UPDATE CASCADE ON DELETE RESTRICT
) CHARACTER SET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `emprestimos` (
    `emprestimo_id` bigint unsigned NOT NULL AUTO_INCREMENT,
    `conta_id` bigint unsigned NOT NULL,
    `valor_solicitado` decimal(15,2) NOT NULL,
    `taxa_juros_mensal` decimal(5,2) NOT NULL DEFAULT 0.0,
    `quantidade_parcelas` smallint unsigned NOT NULL,
    `status` enum('SOLICITADO','APROVADO','REPROVADO','QUITADO') CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL DEFAULT 'SOLICITADO',
    `data_solicitacao` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `data_aprovacao` date NULL,
    CONSTRAINT `PK_emprestimos` PRIMARY KEY (`emprestimo_id`),
    CONSTRAINT `chk_emprestimos_juros` CHECK (taxa_juros_mensal >= 0),
    CONSTRAINT `chk_emprestimos_parcelas` CHECK (quantidade_parcelas > 0),
    CONSTRAINT `chk_emprestimos_valor` CHECK (valor_solicitado > 0),
    CONSTRAINT `fk_emprestimos_conta` FOREIGN KEY (`conta_id`) REFERENCES `contas_bancarias` (`conta_id`) ON UPDATE CASCADE ON DELETE RESTRICT
) CHARACTER SET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `movimentacoes` (
    `movimentacao_id` bigint unsigned NOT NULL AUTO_INCREMENT,
    `conta_id` bigint unsigned NOT NULL,
    `tipo` enum('DEPOSITO','SAQUE','TRANSFERENCIA_ENTRADA','TRANSFERENCIA_SAIDA','RENDIMENTO','TARIFA','PAGAMENTO_EMPRESTIMO') CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
    `valor` decimal(15,2) NOT NULL,
    `saldo_apos` decimal(15,2) NULL,
    `descricao` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL,
    `data_movimentacao` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT `PK_movimentacoes` PRIMARY KEY (`movimentacao_id`),
    CONSTRAINT `chk_movimentacoes_valor` CHECK (valor > 0),
    CONSTRAINT `fk_movimentacoes_conta` FOREIGN KEY (`conta_id`) REFERENCES `contas_bancarias` (`conta_id`) ON UPDATE CASCADE ON DELETE RESTRICT
) CHARACTER SET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `transferencias` (
    `transferencia_id` bigint unsigned NOT NULL AUTO_INCREMENT,
    `conta_origem_id` bigint unsigned NOT NULL,
    `conta_destino_id` bigint unsigned NOT NULL,
    `valor` decimal(15,2) NOT NULL,
    `status` enum('PENDENTE','CONCLUIDA','CANCELADA') CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL DEFAULT 'PENDENTE',
    `descricao` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL,
    `data_transferencia` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT `PK_transferencias` PRIMARY KEY (`transferencia_id`),
    CONSTRAINT `chk_transferencias_contas_diferentes` CHECK (conta_origem_id <> conta_destino_id),
    CONSTRAINT `chk_transferencias_valor` CHECK (valor > 0),
    CONSTRAINT `fk_transferencias_destino` FOREIGN KEY (`conta_destino_id`) REFERENCES `contas_bancarias` (`conta_id`) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT `fk_transferencias_origem` FOREIGN KEY (`conta_origem_id`) REFERENCES `contas_bancarias` (`conta_id`) ON UPDATE RESTRICT ON DELETE RESTRICT
) CHARACTER SET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE UNIQUE INDEX `uq_clientes_cpf` ON `clientes` (`cpf`);

CREATE UNIQUE INDEX `uq_clientes_email` ON `clientes` (`email`);

CREATE INDEX `idx_contas_cliente` ON `contas_bancarias` (`cliente_id`);

CREATE INDEX `idx_contas_tipo` ON `contas_bancarias` (`tipo_conta_id`);

CREATE UNIQUE INDEX `uq_contas_numero` ON `contas_bancarias` (`numero_conta`);

CREATE INDEX `idx_emprestimos_conta` ON `emprestimos` (`conta_id`);

CREATE INDEX `idx_movimentacoes_conta_data` ON `movimentacoes` (`conta_id`, `data_movimentacao`);

CREATE UNIQUE INDEX `uq_tipos_conta_codigo` ON `tipos_conta` (`codigo`);

CREATE INDEX `idx_transferencias_destino` ON `transferencias` (`conta_destino_id`);

CREATE INDEX `idx_transferencias_origem` ON `transferencias` (`conta_origem_id`);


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
        

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261204190230_CriacaoInicial', '9.0.0');

COMMIT;

