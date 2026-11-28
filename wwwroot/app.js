const API_URL = "/api";
let tokenJwt = sessionStorage.getItem("tokenJwt") || "";
let usuarioAtual = JSON.parse(sessionStorage.getItem("usuarioAtual") || "null");

// Inicialização ao carregar a página
document.addEventListener("DOMContentLoaded", () => {
    if (tokenJwt && usuarioAtual) {
        ativarPainelLogado();
    }
});

// Helper para formatar valores em Real (R$)
function formatarMoeda(valor) {
    return Number(valor).toLocaleString("pt-BR", { style: "currency", currency: "BRL" });
}

// Helper para exibir alertas Bootstrap na tela
function mostrarAlerta(mensagem, tipo = "success") {
    const area = document.getElementById("areaAlertas");
    area.innerHTML = `
        <div class="alert alert-${tipo} alert-dismissible fade show" role="alert">
            ${mensagem}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>`;
}

// Extrai mensagem de erro amigável da resposta da API (incluindo validações de DTO)
async function extrairErroApi(resposta) {
    try {
        const dados = await resposta.json();
        if (dados.erro) return dados.erro;
        if (dados.errors) {
            return Object.values(dados.errors).flat().join(" | ");
        }
    } catch {
        // Caso a resposta não tenha corpo JSON
    }
    if (resposta.status === 401) return "Sessão expirada ou não autorizada. Faça login novamente.";
    if (resposta.status === 403) return "Acesso negado para o seu perfil.";
    return `Erro na requisição (Status ${resposta.status}).`;
}

// Função centralizada de Fetch com Token JWT
async function fetchAutenticado(endpoint, opcoes = {}) {
    const headers = {
        "Content-Type": "application/json",
        "Authorization": `Bearer ${tokenJwt}`,
        ...(opcoes.headers || {})
    };

    const resposta = await fetch(`${API_URL}${endpoint}`, {
        ...opcoes,
        headers
    });

    if (!resposta.ok) {
        const msgErro = await extrairErroApi(resposta);
        throw new Error(msgErro);
    }

    // Status 204 (No Content - usado no DELETE) não retorna JSON
    if (resposta.status === 204) return null;
    return await resposta.json();
}

// --- AUTENTICAÇÃO (LOGIN / LOGOUT) ---

function preencherLogin(email, cpf) {
    document.getElementById("loginEmail").value = email;
    document.getElementById("loginCpf").value = cpf;
}

document.getElementById("formLogin").addEventListener("submit", async (e) => {
    e.preventDefault();
    const email = document.getElementById("loginEmail").value.trim();
    const cpf = document.getElementById("loginCpf").value.trim();

    try {
        const resposta = await fetch(`${API_URL}/Auth/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ email, cpf })
        });

        if (!resposta.ok) {
            const msg = await extrairErroApi(resposta);
            throw new Error(msg);
        }

        const dados = await resposta.json();
        tokenJwt = dados.token;
        usuarioAtual = {
            clienteId: dados.clienteId,
            nome: dados.nome,
            perfil: dados.perfil
        };

        sessionStorage.setItem("tokenJwt", tokenJwt);
        sessionStorage.setItem("usuarioAtual", JSON.stringify(usuarioAtual));

        document.getElementById("areaAlertas").innerHTML = "";
        ativarPainelLogado();
    } catch (erro) {
        mostrarAlerta(erro.message, "danger");
    }
});

function ativarPainelLogado() {
    document.getElementById("secaoLogin").classList.add("d-none");
    document.getElementById("secaoSistema").classList.remove("d-none");
    document.getElementById("infoUsuarioLogado").classList.remove("d-none");

    document.getElementById("nomeUsuarioBadge").textContent = usuarioAtual.nome;
    document.getElementById("perfilUsuarioBadge").textContent = usuarioAtual.perfil;

    if (usuarioAtual.perfil === "Gerente") {
        document.getElementById("secaoCadastroGerente").classList.remove("d-none");
        carregarCombosGerente();
    } else {
        document.getElementById("secaoCadastroGerente").classList.add("d-none");
    }

    carregarContas();
}

function logout() {
    tokenJwt = "";
    usuarioAtual = null;
    sessionStorage.clear();
    document.getElementById("secaoSistema").classList.add("d-none");
    document.getElementById("infoUsuarioLogado").classList.add("d-none");
    document.getElementById("secaoLogin").classList.remove("d-none");
    document.getElementById("areaAlertas").innerHTML = "";
}

// --- LISTAGEM DE CONTAS (GET) ---

async function carregarContas() {
    try {
        const contas = await fetchAutenticado("/Contas");
        const tbody = document.getElementById("tabelaContasBody");
        const selectOperacao = document.getElementById("selectContaOperacao");
        const selectOrigem = document.getElementById("selectContaOrigem");

        tbody.innerHTML = "";
        selectOperacao.innerHTML = "";
        selectOrigem.innerHTML = "";

        if (contas.length === 0) {
            tbody.innerHTML = `<tr><td colspan="9" class="text-center text-muted">Nenhuma conta encontrada.</td></tr>`;
            return;
        }

        contas.forEach(c => {
            const badgeStatus = c.status === "ATIVA"
                ? "bg-success"
                : (c.status === "BLOQUEADA" ? "bg-warning text-dark" : "bg-secondary");

            const botoesGerente = usuarioAtual.perfil === "Gerente"
                ? `
                    <button class="btn btn-sm btn-outline-warning" title="Editar"
                            onclick="abrirModalEditar(${c.contaId}, '${c.numeroConta}', '${c.status}', ${c.limiteEspecial})">
                        <i class="bi bi-pencil"></i>
                    </button>
                    <button class="btn btn-sm btn-outline-danger" title="Excluir"
                            onclick="excluirConta(${c.contaId}, '${c.numeroConta}')">
                        <i class="bi bi-trash"></i>
                    </button>`
                : "";

            tbody.innerHTML += `
                <tr>
                    <td>${c.contaId}</td>
                    <td class="fw-bold">${c.numeroConta}</td>
                    <td>${c.nomeTitular}</td>
                    <td>${c.tipoConta} <small class="text-muted">(${formatarMoeda(c.tarifaSaque)})</small></td>
                    <td class="saldo-destaque">${formatarMoeda(c.saldo)}</td>
                    <td>${formatarMoeda(c.limiteEspecial)}</td>
                    <td class="fw-semibold">${formatarMoeda(c.saldoDisponivelTotal)}</td>
                    <td><span class="badge ${badgeStatus}">${c.status}</span></td>
                    <td class="text-end">
                        <button class="btn btn-sm btn-outline-info" title="Ver Extrato"
                                onclick="verExtrato(${c.contaId}, '${c.numeroConta}')">
                            <i class="bi bi-receipt"></i>
                        </button>
                        ${botoesGerente}
                    </td>
                </tr>`;

            const optionHtml = `<option value="${c.contaId}">${c.numeroConta} - ${c.nomeTitular} (${formatarMoeda(c.saldo)})</option>`;
            selectOperacao.innerHTML += optionHtml;
            selectOrigem.innerHTML += optionHtml;
        });
    } catch (erro) {
        mostrarAlerta(erro.message, "danger");
    }
}

// --- OPERAÇÕES FINANCEIRAS (POST) ---

async function realizarOperacao(tipo) {
    const contaId = document.getElementById("selectContaOperacao").value;
    const valor = parseFloat(document.getElementById("valorOperacao").value);
    const descricao = document.getElementById("descOperacao").value.trim();

    if (!contaId || isNaN(valor) || valor <= 0) {
        mostrarAlerta("Selecione uma conta e informe um valor maior que zero.", "warning");
        return;
    }

    try {
        const res = await fetchAutenticado(`/Contas/${contaId}/${tipo}`, {
            method: "POST",
            body: JSON.stringify({ valor, descricao })
        });

        document.getElementById("valorOperacao").value = "";
        document.getElementById("descOperacao").value = "";
        mostrarAlerta(`${res.mensagem} Novo saldo: <strong>${formatarMoeda(res.conta.saldo)}</strong>.`, "success");
        await carregarContas();
    } catch (erro) {
        mostrarAlerta(erro.message, "danger");
    }
}

async function aplicarRendimento() {
    const contaId = document.getElementById("selectContaOperacao").value;
    if (!contaId) return;

    try {
        const res = await fetchAutenticado(`/Contas/${contaId}/rendimento`, {
            method: "POST"
        });
        mostrarAlerta(`${res.mensagem} Novo saldo: <strong>${formatarMoeda(res.conta.saldo)}</strong>.`, "success");
        await carregarContas();
    } catch (erro) {
        mostrarAlerta(erro.message, "danger");
    }
}

document.getElementById("formTransferencia").addEventListener("submit", async (e) => {
    e.preventDefault();
    const contaOrigemId = parseInt(document.getElementById("selectContaOrigem").value);
    const contaDestinoId = parseInt(document.getElementById("contaDestinoId").value);
    const valor = parseFloat(document.getElementById("valorTransferencia").value);
    const descricao = document.getElementById("descTransferencia").value.trim();

    try {
        const res = await fetchAutenticado("/Contas/transferir", {
            method: "POST",
            body: JSON.stringify({ contaOrigemId, contaDestinoId, valor, descricao })
        });

        document.getElementById("formTransferencia").reset();
        mostrarAlerta(res.mensagem, "success");
        await carregarContas();
    } catch (erro) {
        mostrarAlerta(erro.message, "danger");
    }
});

// --- CRUD DO GERENTE (POST, PUT, DELETE) ---

async function carregarCombosGerente() {
    try {
        const [clientes, tipos] = await Promise.all([
            fetchAutenticado("/Contas/clientes"),
            fetchAutenticado("/Contas/tipos")
        ]);

        const selCliente = document.getElementById("novoClienteId");
        selCliente.innerHTML = clientes.map(c =>
            `<option value="${c.clienteId}">${c.nome} (CPF: ${c.cpf})</option>`
        ).join("");

        const selTipo = document.getElementById("novoTipoContaId");
        selTipo.innerHTML = tipos.map(t =>
            `<option value="${t.tipoContaId}">${t.nome} (Tarifa: ${formatarMoeda(t.tarifaSaque)})</option>`
        ).join("");
    } catch (erro) {
        mostrarAlerta(erro.message, "danger");
    }
}

document.getElementById("formNovaConta").addEventListener("submit", async (e) => {
    e.preventDefault();
    const payload = {
        numeroConta: document.getElementById("novoNumeroConta").value.trim(),
        clienteId: parseInt(document.getElementById("novoClienteId").value),
        tipoContaId: parseInt(document.getElementById("novoTipoContaId").value),
        depositoInicial: parseFloat(document.getElementById("novoDepositoInicial").value) || 0
    };

    try {
        const contaCriada = await fetchAutenticado("/Contas", {
            method: "POST",
            body: JSON.stringify(payload)
        });

        document.getElementById("formNovaConta").reset();
        mostrarAlerta(`Conta <strong>${contaCriada.numeroConta}</strong> criada com sucesso!`, "success");
        await carregarContas();
    } catch (erro) {
        mostrarAlerta(erro.message, "danger");
    }
});

function abrirModalEditar(id, numeroConta, status, limiteEspecial) {
    document.getElementById("editContaId").value = id;
    document.getElementById("editContaNumero").textContent = numeroConta;
    document.getElementById("editStatus").value = status;
    document.getElementById("editLimiteEspecial").value = limiteEspecial;

    const modal = new bootstrap.Modal(document.getElementById("modalEditarConta"));
    modal.show();
}

document.getElementById("formEditarConta").addEventListener("submit", async (e) => {
    e.preventDefault();
    const id = document.getElementById("editContaId").value;
    const payload = {
        status: document.getElementById("editStatus").value,
        limiteEspecial: parseFloat(document.getElementById("editLimiteEspecial").value)
    };

    try {
        await fetchAutenticado(`/Contas/${id}`, {
            method: "PUT",
            body: JSON.stringify(payload)
        });

        bootstrap.Modal.getInstance(document.getElementById("modalEditarConta")).hide();
        mostrarAlerta("Dados da conta atualizados com sucesso!", "success");
        await carregarContas();
    } catch (erro) {
        mostrarAlerta(erro.message, "danger");
    }
});

async function excluirConta(id, numeroConta) {
    if (!confirm(`Deseja realmente excluir a conta ${numeroConta}? (Permitido apenas para contas sem movimentações)`)) {
        return;
    }

    try {
        await fetchAutenticado(`/Contas/${id}`, { method: "DELETE" });
        mostrarAlerta(`Conta ${numeroConta} excluída com sucesso!`, "success");
        await carregarContas();
    } catch (erro) {
        mostrarAlerta(erro.message, "danger");
    }
}

// --- EXTRATO DA CONTA (GET) ---

async function verExtrato(id, numeroConta) {
    try {
        const movimentacoes = await fetchAutenticado(`/Contas/${id}/extrato`);
        document.getElementById("extratoContaNumero").textContent = numeroConta;

        const tbody = document.getElementById("tabelaExtratoBody");
        if (movimentacoes.length === 0) {
            tbody.innerHTML = `<tr><td colspan="5" class="text-center text-muted">Nenhuma movimentação registrada.</td></tr>`;
        } else {
            tbody.innerHTML = movimentacoes.map(m => `
                <tr>
                    <td>${new Date(m.dataMovimentacao).toLocaleString("pt-BR")}</td>
                    <td><span class="badge bg-secondary">${m.tipo}</span></td>
                    <td>${formatarMoeda(m.valor)}</td>
                    <td>${m.saldoApos !== null ? formatarMoeda(m.saldoApos) : "-"}</td>
                    <td>${m.descricao || ""}</td>
                </tr>
            `).join("");
        }

        const modal = new bootstrap.Modal(document.getElementById("modalExtrato"));
        modal.show();
    } catch (erro) {
        mostrarAlerta(erro.message, "danger");
    }
}