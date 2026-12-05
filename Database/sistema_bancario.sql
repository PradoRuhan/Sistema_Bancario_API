-- SISTEMA BANCARIO - BANCO OFICIAL PARA A SPRINT DA API

DROP DATABASE IF EXISTS sistema_bancario_sprint2;
CREATE DATABASE sistema_bancario_sprint2
    CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE sistema_bancario_sprint2;

-- 1. CLIENTES
CREATE TABLE clientes (
    cliente_id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    nome VARCHAR(120) NOT NULL,
    cpf CHAR(11) NOT NULL,
    email VARCHAR(150) NULL,
    telefone VARCHAR(20) NULL,
    data_cadastro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ativo BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT pk_clientes PRIMARY KEY (cliente_id),
    CONSTRAINT uq_clientes_cpf UNIQUE (cpf),
    CONSTRAINT uq_clientes_email UNIQUE (email),
    CONSTRAINT chk_clientes_cpf CHECK (CHAR_LENGTH(cpf) = 11)
) ENGINE=InnoDB;

-- 2. TIPOS DE CONTA
CREATE TABLE tipos_conta (
    tipo_conta_id SMALLINT UNSIGNED NOT NULL AUTO_INCREMENT,
    codigo VARCHAR(25) NOT NULL,
    nome VARCHAR(60) NOT NULL,
    descricao VARCHAR(255) NULL,
    tarifa_saque DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    taxa_rendimento_mensal DECIMAL(5,2) NOT NULL DEFAULT 0.00,
    limite_especial_padrao DECIMAL(15,2) NOT NULL DEFAULT 0.00,
    CONSTRAINT pk_tipos_conta PRIMARY KEY (tipo_conta_id),
    CONSTRAINT uq_tipos_conta_codigo UNIQUE (codigo),
    CONSTRAINT chk_tipos_conta_tarifa CHECK (tarifa_saque >= 0),
    CONSTRAINT chk_tipos_conta_rendimento CHECK (taxa_rendimento_mensal >= 0),
    CONSTRAINT chk_tipos_conta_limite CHECK (limite_especial_padrao >= 0)
) ENGINE=InnoDB;

-- 3. CONTAS BANCARIAS
CREATE TABLE contas_bancarias (
    conta_id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    numero_conta VARCHAR(20) NOT NULL,
    cliente_id BIGINT UNSIGNED NOT NULL,
    tipo_conta_id SMALLINT UNSIGNED NOT NULL,
    saldo DECIMAL(15,2) NOT NULL DEFAULT 0.00,
    limite_especial DECIMAL(15,2) NOT NULL DEFAULT 0.00,
    status ENUM('ATIVA','BLOQUEADA','ENCERRADA') NOT NULL DEFAULT 'ATIVA',
    data_abertura DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_contas_bancarias PRIMARY KEY (conta_id),
    CONSTRAINT uq_contas_numero UNIQUE (numero_conta),
    CONSTRAINT chk_contas_limite CHECK (limite_especial >= 0),
    CONSTRAINT chk_contas_saldo_limite CHECK (saldo >= -limite_especial),
    CONSTRAINT fk_contas_cliente FOREIGN KEY (cliente_id)
        REFERENCES clientes(cliente_id) ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_contas_tipo FOREIGN KEY (tipo_conta_id)
        REFERENCES tipos_conta(tipo_conta_id) ON UPDATE CASCADE ON DELETE RESTRICT,
    INDEX idx_contas_cliente (cliente_id),
    INDEX idx_contas_tipo (tipo_conta_id)
) ENGINE=InnoDB;

-- 4. MOVIMENTACOES
CREATE TABLE movimentacoes (
    movimentacao_id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    conta_id BIGINT UNSIGNED NOT NULL,
    tipo ENUM('DEPOSITO','SAQUE','TRANSFERENCIA_ENTRADA',
              'TRANSFERENCIA_SAIDA','RENDIMENTO','TARIFA',
              'PAGAMENTO_EMPRESTIMO') NOT NULL,
    valor DECIMAL(15,2) NOT NULL,
    saldo_apos DECIMAL(15,2) NULL,
    descricao VARCHAR(255) NULL,
    data_movimentacao DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_movimentacoes PRIMARY KEY (movimentacao_id),
    CONSTRAINT chk_movimentacoes_valor CHECK (valor > 0),
    CONSTRAINT fk_movimentacoes_conta FOREIGN KEY (conta_id)
        REFERENCES contas_bancarias(conta_id) ON UPDATE CASCADE ON DELETE RESTRICT,
    INDEX idx_movimentacoes_conta_data (conta_id, data_movimentacao)
) ENGINE=InnoDB;

-- 5. TRANSFERENCIAS
CREATE TABLE transferencias (
    transferencia_id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    conta_origem_id BIGINT UNSIGNED NOT NULL,
    conta_destino_id BIGINT UNSIGNED NOT NULL,
    valor DECIMAL(15,2) NOT NULL,
    status ENUM('PENDENTE','CONCLUIDA','CANCELADA') NOT NULL DEFAULT 'PENDENTE',
    descricao VARCHAR(255) NULL,
    data_transferencia DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_transferencias PRIMARY KEY (transferencia_id),
    CONSTRAINT chk_transferencias_valor CHECK (valor > 0),
    CONSTRAINT chk_transferencias_contas_diferentes
		CHECK (conta_origem_id <> conta_destino_id),
        
	CONSTRAINT fk_transferencias_origem FOREIGN KEY (conta_origem_id)
		REFERENCES contas_bancarias(conta_id) ON UPDATE RESTRICT ON DELETE RESTRICT,
	CONSTRAINT fk_transferencias_destino FOREIGN KEY (conta_destino_id)
		REFERENCES contas_bancarias(conta_id) ON UPDATE RESTRICT ON DELETE RESTRICT,
        
	INDEX idx_transferencias_origem (conta_origem_id),
    INDEX idx_transferencias_destino (conta_destino_id)    
    
) ENGINE=InnoDB;

-- 6. EMPRESTIMOS
CREATE TABLE emprestimos (
    emprestimo_id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    conta_id BIGINT UNSIGNED NOT NULL,
    valor_solicitado DECIMAL(15,2) NOT NULL,
    taxa_juros_mensal DECIMAL(5,2) NOT NULL DEFAULT 0.00,
    quantidade_parcelas SMALLINT UNSIGNED NOT NULL,
    status ENUM('SOLICITADO','APROVADO','REPROVADO','QUITADO')
        NOT NULL DEFAULT 'SOLICITADO',
    data_solicitacao DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    data_aprovacao DATE NULL,
    CONSTRAINT pk_emprestimos PRIMARY KEY (emprestimo_id),
    CONSTRAINT chk_emprestimos_valor CHECK (valor_solicitado > 0),
    CONSTRAINT chk_emprestimos_juros CHECK (taxa_juros_mensal >= 0),
    CONSTRAINT chk_emprestimos_parcelas CHECK (quantidade_parcelas > 0),
    CONSTRAINT fk_emprestimos_conta FOREIGN KEY (conta_id)
        REFERENCES contas_bancarias(conta_id) ON UPDATE CASCADE ON DELETE RESTRICT,
    INDEX idx_emprestimos_conta (conta_id)
) ENGINE=InnoDB;

-- DADOS DE DEMONSTRACAO (todos ficticios)
INSERT INTO clientes (cliente_id,nome,cpf,email,telefone,ativo) VALUES
(1,'Ana Souza','12345678901','ana.souza@example.com','71990001111',TRUE),
(2,'Bruno Lima','23456789012','bruno.lima@example.com','71990002222',TRUE),
(3,'Carla Mendes','34567890123','carla.mendes@example.com','71990003333',TRUE);

INSERT INTO tipos_conta
(tipo_conta_id,codigo,nome,descricao,tarifa_saque,taxa_rendimento_mensal,limite_especial_padrao) VALUES
(1,'CORRENTE','Conta Corrente','Conta para movimentacoes do dia a dia.',2.50,0.00,0.00),
(2,'POUPANCA','Conta Poupanca','Conta destinada a guardar dinheiro e obter rendimento.',0.00,0.50,0.00),
(3,'EMPRESARIAL','Conta Empresarial','Conta para atividade empresarial.',1.50,0.00,5000.00);

INSERT INTO contas_bancarias
(conta_id,numero_conta,cliente_id,tipo_conta_id,saldo,limite_especial,status) VALUES
(1,'1001-0',1,1,2800.00,0.00,'ATIVA'),
(2,'2001-0',2,2,3500.00,0.00,'ATIVA'),
(3,'3001-0',3,3,14500.00,5000.00,'ATIVA');

INSERT INTO movimentacoes
(movimentacao_id,conta_id,tipo,valor,saldo_apos,descricao) VALUES
(1,1,'DEPOSITO',2000.00,2000.00,'Deposito inicial'),
(2,1,'DEPOSITO',800.00,2800.00,'Deposito complementar'),
(3,1,'SAQUE',500.00,2300.00,'Saque demonstrativo'),
(4,2,'DEPOSITO',3500.00,3500.00,'Deposito inicial na poupanca'),
(5,3,'DEPOSITO',15000.00,15000.00,'Deposito inicial empresarial'),
(6,3,'TRANSFERENCIA_SAIDA',500.00,14500.00,'Transferencia para conta 1001-0'),
(7,1,'TRANSFERENCIA_ENTRADA',500.00,2800.00,'Transferencia recebida da conta 3001-0');

INSERT INTO transferencias
(transferencia_id,conta_origem_id,conta_destino_id,valor,status,descricao) VALUES
(1,3,1,500.00,'CONCLUIDA','Transferencia demonstrativa entre contas');

INSERT INTO emprestimos
(emprestimo_id,conta_id,valor_solicitado,taxa_juros_mensal,quantidade_parcelas,status,data_aprovacao) VALUES
(1,3,20000.00,1.50,24,'APROVADO',CURRENT_DATE());

-- VIEW
CREATE VIEW vw_resumo_contas AS
SELECT cb.conta_id, cb.numero_conta, c.cliente_id,
       c.nome AS nome_titular, tc.codigo AS codigo_tipo_conta,
       tc.nome AS tipo_conta, cb.saldo, cb.limite_especial,
       cb.status, cb.data_abertura
FROM contas_bancarias cb
INNER JOIN clientes c ON c.cliente_id = cb.cliente_id
INNER JOIN tipos_conta tc ON tc.tipo_conta_id = cb.tipo_conta_id;

-- VALIDACAO: resultado esperado: 3, 3, 3, 7, 1, 1 registros.
SELECT 'clientes' AS tabela, COUNT(*) AS quantidade FROM clientes
UNION ALL SELECT 'tipos_conta', COUNT(*) FROM tipos_conta
UNION ALL SELECT 'contas_bancarias', COUNT(*) FROM contas_bancarias
UNION ALL SELECT 'movimentacoes', COUNT(*) FROM movimentacoes
UNION ALL SELECT 'transferencias', COUNT(*) FROM transferencias
UNION ALL SELECT 'emprestimos', COUNT(*) FROM emprestimos;

-- Teste de JOIN
SELECT cb.numero_conta, c.nome AS titular, tc.nome AS tipo_conta,
       cb.saldo, cb.status
FROM contas_bancarias cb
JOIN clientes c ON c.cliente_id = cb.cliente_id
JOIN tipos_conta tc ON tc.tipo_conta_id = cb.tipo_conta_id
ORDER BY cb.conta_id;

-- Teste da view
SELECT * FROM vw_resumo_contas ORDER BY nome_titular;

-- FIM. Regras de negocio (juros, tarifas, saldo disponivel e transferencia
-- atomica) serao implementadas nos Services da API C#.
