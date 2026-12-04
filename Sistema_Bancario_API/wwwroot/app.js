const API_URL = "/api";

let tokenJwt = sessionStorage.getItem("tokenJwt") || "";
let usuarioAtual = JSON.parse(
    sessionStorage.getItem("usuarioAtual") || "null"
);

// Inicialização da aplicação
document.addEventListener("DOMContentLoaded", () => {
    if (tokenJwt && usuarioAtual) {
        ativarPainelLogado();
    }
});

// Formatação de valores monetários
function formatarMoeda(valor) {
    return Number(valor).toLocaleString("pt-BR", {
        style: "currency",
        currency: "BRL"
    });
}

// Proteção contra injeção de HTML (XSS)
function escaparHtml(valor) {
    return String(valor ?? "")
        .replace(/&/g, "&amp;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;")
        .replace(/"/g, "&quot;")
        .replace(/'/g, "&#39;");
}

// Exibição de alertas Bootstrap
function mostrarAlerta(mensagem, tipo = "success") {
    const area = document.getElementById("areaAlertas");

    area.innerHTML = `
        <div class="alert alert-${tipo} alert-dismissible fade show"
             role="alert">
            ${escaparHtml(mensagem)}
            <button type="button"
                    class="btn-close"
                    data-bs-dismiss="alert">
            </button>
        </div>`;
}

// Tratamento dos erros retornados pela API
async function extrairErroApi(resposta) {
    try {
        const dados = await resposta.json();

        if (dados.erro) {
            return dados.erro;
        }

        if (dados.errors) {
            return Object.values(dados.errors)
                .flat()
                .join(" | ");
        }
    } catch {
        // Resposta sem conteúdo JSON
    }

    if (resposta.status === 401) {
        return "Sessão expirada ou não autorizada. Faça login novamente.";
    }

    if (resposta.status === 403) {
        return "Acesso negado para o seu perfil.";
    }

    return `Erro na requisição (Status ${resposta.status}).`;
}

// Requisições autenticadas com JWT
async function fetchAutenticado(endpoint, opcoes = {}) {
    const tokenDaRequisicao = tokenJwt;

    const headers = {
        "Content-Type": "application/json",
        "Authorization": `Bearer ${tokenDaRequisicao}`,
        ...(opcoes.headers || {})
    };

    const resposta = await fetch(`${API_URL}${endpoint}`, {
        ...opcoes,
        headers
    });

    if (tokenDaRequisicao !== tokenJwt) {
        throw new Error("A sessão foi encerrada ou alterada.");
    }

    if (!resposta.ok) {
        const msgErro = await extrairErroApi(resposta);

        if (resposta.status === 401 &&
            tokenDaRequisicao === tokenJwt) {
            logout();
        }

        throw new Error(msgErro);
    }

    // DELETE pode retornar 204 sem conteúdo
    if (resposta.status === 204) {
        return null;
    }

    const dados = await resposta.json();

    if (tokenDaRequisicao !== tokenJwt) {
        throw new Error("A sessão foi encerrada ou alterada.");
    }

    return dados;
}

// ============================================
// AUTENTICAÇÃO - LOGIN E LOGOUT
// ============================================

function preencherLogin(email, cpf) {
    document.getElementById("loginEmail").value = email;

    // Não preencher automaticamente a credencial do gerente
    document.getElementById("loginCpf").value =
        email.toLowerCase() === "gerente@banco.com" ? "" : cpf;
}

document.getElementById("formLogin")
    .addEventListener("submit", async (e) => {

        e.preventDefault();

        const email = document
            .getElementById("loginEmail").value.trim();

        const cpf = document
            .getElementById("loginCpf").value.trim();

        if (!/^[0-9]{11}$/.test(cpf)) {
            mostrarAlerta(
                "O CPF deve conter exatamente 11 números.",
                "warning"
            );
            return;
        }

        try {
            const resposta = await fetch(`${API_URL}/Auth/login`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({ email, cpf })
            });

            if (!resposta.ok) {
                throw new Error(await extrairErroApi(resposta));
            }

            const dados = await resposta.json();

            tokenJwt = dados.token;

            usuarioAtual = {
                clienteId: dados.clienteId,
                nome: dados.nome,
                perfil: dados.perfil
            };

            sessionStorage.setItem("tokenJwt", tokenJwt);

            sessionStorage.setItem(
                "usuarioAtual",
                JSON.stringify(usuarioAtual)
            );

            document.getElementById("areaAlertas").innerHTML = "";
            document.getElementById("formLogin").reset();

            ativarPainelLogado();

        } catch (erro) {
            mostrarAlerta(erro.message, "danger");
        }
    });

// Exibe o painel de acordo com o perfil autenticado
function ativarPainelLogado() {
    document.getElementById("secaoLogin")
        .classList.add("d-none");

    document.getElementById("secaoSistema")
        .classList.remove("d-none");

    document.getElementById("infoUsuarioLogado")
        .classList.remove("d-none");

    document.getElementById("nomeUsuarioBadge")
        .textContent = usuarioAtual.nome;

    document.getElementById("perfilUsuarioBadge")
        .textContent = usuarioAtual.perfil;

    if (usuarioAtual.perfil === "Gerente") {
        document.getElementById("secaoCadastroGerente")
            .classList.remove("d-none");

        carregarCombosGerente();
    } else {
        document.getElementById("secaoCadastroGerente")
            .classList.add("d-none");
    }

    carregarContas();
}

// Encerramento e limpeza da sessão
function logout() {
    tokenJwt = "";
    usuarioAtual = null;

    sessionStorage.removeItem("tokenJwt");
    sessionStorage.removeItem("usuarioAtual");

    document.getElementById("secaoSistema")
        .classList.add("d-none");

    document.getElementById("secaoCadastroGerente")
        .classList.add("d-none");

    document.getElementById("infoUsuarioLogado")
        .classList.add("d-none");

    document.getElementById("secaoLogin")
        .classList.remove("d-none");

    document.getElementById("nomeUsuarioBadge").textContent = "";
    document.getElementById("perfilUsuarioBadge").textContent = "";

    document.getElementById("tabelaContasBody").innerHTML = "";
    document.getElementById("tabelaExtratoBody").innerHTML = "";
    document.getElementById("selectContaOperacao").innerHTML = "";
    document.getElementById("selectContaOrigem").innerHTML = "";
    document.getElementById("novoClienteId").innerHTML = "";
    document.getElementById("novoTipoContaId").innerHTML = "";

    // Fechamento dos modais abertos
    for (const id of ["modalEditarConta", "modalExtrato"]) {
        const elemento = document.getElementById(id);

        bootstrap.Modal.getInstance(elemento)?.hide();
    }

    document.getElementById("editContaNumero").textContent = "";
    document.getElementById("extratoContaNumero").textContent = "";

    document.getElementById("formLogin").reset();
    document.getElementById("formTransferencia").reset();
    document.getElementById("formNovaConta").reset();
    document.getElementById("formEditarConta").reset();

    document.getElementById("editContaId").value = "";
    document.getElementById("valorOperacao").value = "";
    document.getElementById("descOperacao").value = "";
    document.getElementById("areaAlertas").innerHTML = "";
}
// ============================================
// LISTAGEM DE CONTAS BANCÁRIAS - GET
// ============================================

async function carregarContas() {
    try {
        const contas = await fetchAutenticado("/Contas");

        const tbody = document.getElementById("tabelaContasBody");

        const selectOperacao = document
            .getElementById("selectContaOperacao");

        const selectOrigem = document
            .getElementById("selectContaOrigem");

        tbody.innerHTML = "";
        selectOperacao.innerHTML = "";
        selectOrigem.innerHTML = "";

        if (contas.length === 0) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="9" class="text-center text-muted">
                        Nenhuma conta encontrada.
                    </td>
                </tr>`;

            return;
        }

        contas.forEach(c => {

            // Cor correspondente ao status da conta
            const badgeStatus = c.status === "ATIVA"
                ? "bg-success"
                : c.status === "BLOQUEADA"
                    ? "bg-warning text-dark"
                    : "bg-secondary";

            // Botões exclusivos do gerente
            const botoesGerente = usuarioAtual.perfil === "Gerente"
                ? `
                    <button class="btn btn-sm btn-outline-warning"
                            title="Editar"
                            data-acao="editar">
                        <i class="bi bi-pencil"></i>
                    </button>

                    <button class="btn btn-sm btn-outline-danger"
                            title="Excluir"
                            data-acao="excluir">
                        <i class="bi bi-trash"></i>
                    </button>`
                : "";

            const linha = document.createElement("tr");

            const saldoDisponivel = c.saldoDisponivelTotal ??
                (Number(c.saldo) + Number(c.limiteEspecial));

            linha.innerHTML = `
                <td>${escaparHtml(c.contaId)}</td>

                <td class="fw-bold">
                    ${escaparHtml(c.numeroConta)}
                </td>

                <td>${escaparHtml(c.nomeTitular)}</td>

                <td>
                    ${escaparHtml(c.tipoConta)}
                    <small class="text-muted">
                        (${formatarMoeda(c.tarifaSaque)})
                    </small>
                </td>

                <td class="saldo-destaque">
                    ${formatarMoeda(c.saldo)}
                </td>

                <td>${formatarMoeda(c.limiteEspecial)}</td>

                <td class="fw-semibold">
                    ${formatarMoeda(saldoDisponivel)}
                </td>

                <td>
                    <span class="badge ${badgeStatus}">
                        ${escaparHtml(c.status)}
                    </span>
                </td>

                <td class="text-end">
                    <button class="btn btn-sm btn-outline-info"
                            title="Ver Extrato"
                            data-acao="extrato">
                        <i class="bi bi-receipt"></i>
                    </button>

                    ${botoesGerente}
                </td>`;

            // Eventos vinculados de forma segura
            linha.querySelector('[data-acao="extrato"]')
                .addEventListener("click", () => {
                    verExtrato(c.contaId, c.numeroConta);
                });

            linha.querySelector('[data-acao="editar"]')
                ?.addEventListener("click", () => {
                    abrirModalEditar(
                        c.contaId,
                        c.numeroConta,
                        c.status,
                        c.limiteEspecial
                    );
                });

            linha.querySelector('[data-acao="excluir"]')
                ?.addEventListener("click", () => {
                    excluirConta(c.contaId, c.numeroConta);
                });

            tbody.appendChild(linha);

            // Preenchimento dos seletores de contas
            const textoOpcao =
                `${c.numeroConta} - ${c.nomeTitular} ` +
                `(${formatarMoeda(c.saldo)})`;

            selectOperacao.add(
                new Option(textoOpcao, c.contaId)
            );

            selectOrigem.add(
                new Option(textoOpcao, c.contaId)
            );
        });

    } catch (erro) {
        mostrarAlerta(erro.message, "danger");
    }
}
// ============================================
// OPERAÇÕES FINANCEIRAS - POST
// ============================================

// Depósito e saque
async function realizarOperacao(tipo) {
    const contaId = document
        .getElementById("selectContaOperacao").value;

    const valor = parseFloat(
        document.getElementById("valorOperacao").value
    );

    const descricao = document
        .getElementById("descOperacao").value.trim();

    if (!contaId || !Number.isFinite(valor) || valor <= 0) {
        mostrarAlerta(
            "Selecione uma conta e informe um valor maior que zero.",
            "warning"
        );
        return;
    }

    if (tipo !== "depositar" && tipo !== "sacar") {
        mostrarAlerta("Operação inválida.", "warning");
        return;
    }

    try {
        const res = await fetchAutenticado(
            `/Contas/${contaId}/${tipo}`,
            {
                method: "POST",
                body: JSON.stringify({ valor, descricao })
            }
        );

        document.getElementById("valorOperacao").value = "";
        document.getElementById("descOperacao").value = "";

        mostrarAlerta(
            `${res.mensagem} Novo saldo: ${formatarMoeda(res.conta.saldo)}.`,
            "success"
        );

        await carregarContas();

    } catch (erro) {
        mostrarAlerta(erro.message, "danger");
    }
}

// Aplicação de rendimento
async function aplicarRendimento() {
    const contaId = document
        .getElementById("selectContaOperacao").value;

    if (!contaId) {
        mostrarAlerta("Selecione uma conta.", "warning");
        return;
    }

    try {
        const res = await fetchAutenticado(
            `/Contas/${contaId}/rendimento`,
            {
                method: "POST"
            }
        );

        mostrarAlerta(
            `${res.mensagem} Novo saldo: ${formatarMoeda(res.conta.saldo)}.`,
            "success"
        );

        await carregarContas();

    } catch (erro) {
        mostrarAlerta(erro.message, "danger");
    }
}

// Transferência entre contas
document.getElementById("formTransferencia")
    .addEventListener("submit", async (e) => {

        e.preventDefault();

        const contaOrigemId = Number(
            document.getElementById("selectContaOrigem").value
        );

        const contaDestinoId = Number(
            document.getElementById("contaDestinoId").value
        );

        const valor = parseFloat(
            document.getElementById("valorTransferencia").value
        );

        const descricao = document
            .getElementById("descTransferencia").value.trim();

        // Validação dos identificadores das contas
        if (!Number.isSafeInteger(contaOrigemId) ||
            !Number.isSafeInteger(contaDestinoId) ||
            contaOrigemId <= 0 ||
            contaDestinoId <= 0) {

            mostrarAlerta(
                "Informe contas de origem e destino válidas.",
                "warning"
            );
            return;
        }

        // Não permite transferência para a própria conta
        if (contaOrigemId === contaDestinoId) {
            mostrarAlerta(
                "A conta de origem deve ser diferente da conta de destino.",
                "warning"
            );
            return;
        }

        if (!Number.isFinite(valor) || valor <= 0) {
            mostrarAlerta(
                "Informe um valor maior que zero.",
                "warning"
            );
            return;
        }

        try {
            const res = await fetchAutenticado(
                "/Contas/transferir",
                {
                    method: "POST",
                    body: JSON.stringify({
                        contaOrigemId,
                        contaDestinoId,
                        valor,
                        descricao
                    })
                }
            );

            document
                .getElementById("formTransferencia").reset();

            mostrarAlerta(res.mensagem, "success");

            await carregarContas();

        } catch (erro) {
            mostrarAlerta(erro.message, "danger");
        }
    });
    // ============================================
// CRUD ADMINISTRATIVO - GERENTE
// ============================================

// Carrega clientes e tipos de conta
async function carregarCombosGerente() {
    try {
        const [clientes, tipos] = await Promise.all([
            fetchAutenticado("/Contas/clientes"),
            fetchAutenticado("/Contas/tipos")
        ]);

        const selCliente = document
            .getElementById("novoClienteId");

        selCliente.innerHTML = "";

        clientes.forEach(c => {
            selCliente.add(
                new Option(
                    `${c.nome} (CPF: ${c.cpf})`,
                    c.clienteId
                )
            );
        });

        const selTipo = document
            .getElementById("novoTipoContaId");

        selTipo.innerHTML = "";

        tipos.forEach(t => {
            selTipo.add(
                new Option(
                    `${t.nome} (Tarifa: ${formatarMoeda(t.tarifaSaque)})`,
                    t.tipoContaId
                )
            );
        });

    } catch (erro) {
        mostrarAlerta(erro.message, "danger");
    }
}

// CREATE - Cadastro de uma nova conta
document.getElementById("formNovaConta")
    .addEventListener("submit", async (e) => {

        e.preventDefault();

        const payload = {
            numeroConta: document
                .getElementById("novoNumeroConta").value.trim(),

            clienteId: parseInt(
                document.getElementById("novoClienteId").value,
                10
            ),

            tipoContaId: parseInt(
                document.getElementById("novoTipoContaId").value,
                10
            ),

            depositoInicial: parseFloat(
                document.getElementById("novoDepositoInicial").value
            ) || 0
        };

        try {
            const contaCriada = await fetchAutenticado(
                "/Contas",
                {
                    method: "POST",
                    body: JSON.stringify(payload)
                }
            );

            document.getElementById("formNovaConta").reset();

            mostrarAlerta(
                `Conta ${contaCriada.numeroConta} criada com sucesso!`,
                "success"
            );

            await carregarContas();

        } catch (erro) {
            mostrarAlerta(erro.message, "danger");
        }
    });

// Abre o modal de edição
function abrirModalEditar(
    id,
    numeroConta,
    status,
    limiteEspecial
) {
    document.getElementById("editContaId").value = id;

    document.getElementById("editContaNumero")
        .textContent = numeroConta;

    document.getElementById("editStatus").value = status;

    document.getElementById("editLimiteEspecial")
        .value = limiteEspecial;

    const modal = bootstrap.Modal.getOrCreateInstance(
        document.getElementById("modalEditarConta")
    );

    modal.show();
}

// UPDATE - Atualização de uma conta
document.getElementById("formEditarConta")
    .addEventListener("submit", async (e) => {

        e.preventDefault();

        const id = document
            .getElementById("editContaId").value;

        const payload = {
            status: document.getElementById("editStatus").value,

            limiteEspecial: parseFloat(
                document.getElementById("editLimiteEspecial").value
            )
        };

        try {
            await fetchAutenticado(
                `/Contas/${id}`,
                {
                    method: "PUT",
                    body: JSON.stringify(payload)
                }
            );

            const modal = bootstrap.Modal.getInstance(
                document.getElementById("modalEditarConta")
            );

            modal?.hide();

            mostrarAlerta(
                "Dados da conta atualizados com sucesso!",
                "success"
            );

            await carregarContas();

        } catch (erro) {
            mostrarAlerta(erro.message, "danger");
        }
    });

// DELETE - Exclusão de uma conta
async function excluirConta(id, numeroConta) {
    const confirmado = confirm(
        `Deseja realmente excluir a conta ${numeroConta}? ` +
        "(Permitido apenas para contas sem movimentações)"
    );

    if (!confirmado) {
        return;
    }

    try {
        await fetchAutenticado(
            `/Contas/${id}`,
            {
                method: "DELETE"
            }
        );

        mostrarAlerta(
            `Conta ${numeroConta} excluída com sucesso!`,
            "success"
        );

        await carregarContas();

    } catch (erro) {
        mostrarAlerta(erro.message, "danger");
    }
}

// ============================================
// EXTRATO BANCÁRIO - GET
// ============================================

async function verExtrato(id, numeroConta) {
    try {
        const movimentacoes = await fetchAutenticado(
            `/Contas/${id}/extrato`
        );

        document.getElementById("extratoContaNumero")
            .textContent = numeroConta;

        const tbody = document
            .getElementById("tabelaExtratoBody");

        if (movimentacoes.length === 0) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="5" class="text-center text-muted">
                        Nenhuma movimentação registrada.
                    </td>
                </tr>`;
        } else {
            tbody.innerHTML = movimentacoes.map(m => `
                <tr>
                    <td>
                        ${new Date(m.dataMovimentacao)
                            .toLocaleString("pt-BR")}
                    </td>

                    <td>
                        <span class="badge bg-secondary">
                            ${escaparHtml(m.tipo)}
                        </span>
                    </td>

                    <td>${formatarMoeda(m.valor)}</td>

                    <td>
                        ${m.saldoApos != null
                            ? formatarMoeda(m.saldoApos)
                            : "-"}
                    </td>

                    <td>${escaparHtml(m.descricao)}</td>
                </tr>
            `).join("");
        }

        const modal = bootstrap.Modal.getOrCreateInstance(
            document.getElementById("modalExtrato")
        );

        modal.show();

    } catch (erro) {
        mostrarAlerta(erro.message, "danger");
    }
}

// ============================================
// FIM DO APP.JS
// SISTEMA BANCÁRIO API - SPRINT 3
// ============================================