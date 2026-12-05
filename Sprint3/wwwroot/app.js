import { ApiError } from "./api.js";
import {
    loginUsuario, cadastrarUsuario, logout,
    isAuthenticated, getLoggedUser, validarSessaoSalva
} from "./auth.js";
import {
    buscarAlunos, cadastrarAluno, excluirAluno,
    matriculaDoAluno, pessoaDoAluno
} from "./alunos.js";
import {
    buscarProfessores, cadastrarProfessor, excluirProfessor,
    matriculaDoProfessor, pessoaDoProfessor
} from "./professores.js";
import {
    buscarNotas, cadastrarNota, excluirNota,
    MATERIAS, idDaNota, matriculaDoVinculo,
    materiaDaNota, unidadeDaNota, valorDaNota
} from "./notas.js";

const $ = (id) => document.getElementById(id);
const state = {
    view: "cadastro",
    alunos: [],
    professores: [],
    notas: [],
    alunoSelecionado: null,
    filtroMateria: "",
    filtroUnidade: ""
};

function escapeHtml(value) {
    return String(value ?? "").replace(/[&<>"']/g, (char) => ({
        "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;"
    }[char]));
}

function pessoaNome(pessoa) {
    return pessoa?.nome ?? pessoa?.Nome ?? "—";
}

function pessoaCpf(pessoa) {
    const cpf = pessoa?.cpf ?? pessoa?.CPF;
    return cpf === undefined || cpf === null ? "—" : cpf;
}

function money(value) {
    const n = Number(value);
    return Number.isFinite(n) ? n.toLocaleString("pt-BR", { style: "currency", currency: "BRL" }) : "—";
}

function showMessage(message, type = "") {
    const box = $("global-message");
    box.textContent = message || "";
    box.className = `message ${type}`;
}

function showAuthMessage(message, type = "") {
    const box = $("auth-message");
    box.textContent = message || "";
    box.className = `message ${type}`;
}

function showApplication(visible) {
    $("auth-screen").hidden = visible;
    $("application").hidden = !visible;
    $("main-nav").hidden = !visible;
    $("session-area").hidden = !visible;

    if (visible) {
        const user = getLoggedUser();
        $("session-user").textContent = user ? `Usuário: ${user}` : "Conectado";
    }
}

function setView(view) {
    state.view = view;
    document.querySelectorAll(".view").forEach((element) => {
        element.hidden = element.id !== `view-${view}`;
    });
    document.querySelectorAll(".nav-link").forEach((button) => {
        button.classList.toggle("active", button.dataset.view === view);
    });
    const titles = {
        cadastro: "Cadastro",
        alunos: "Alunos",
        professores: "Professores"
    };
    $("view-title").textContent = titles[view] || "Sistema Acadêmico";
    showMessage("");
    if (view === "alunos") carregarAlunos();
    if (view === "professores") carregarProfessores();
}

async function executar(acao, sucesso) {
    try {
        await acao();
        if (sucesso) showMessage(sucesso, "success");
    } catch (error) {
        tratarErro(error);
    }
}

function tratarErro(error) {
    if (error instanceof ApiError && error.status === 401) {
        logout();
        showApplication(false);
        showAuthMessage("Sua sessão expirou. Faça login novamente.", "error");
        return;
    }
    if (error instanceof ApiError && error.status === 403) {
        showMessage("A API respondeu 403: operação não autorizada para este usuário.", "error");
        return;
    }
    showMessage(error.message || "Ocorreu um erro inesperado.", "error");
}

async function carregarAlunos() {
    $("students-table").innerHTML = '<tr><td colspan="4" class="empty">Carregando...</td></tr>';
    try {
        state.alunos = await buscarAlunos();
        renderAlunos();
    } catch (error) {
        $("students-table").innerHTML = `<tr><td colspan="4" class="empty">${escapeHtml(error.message)}</td></tr>`;
        tratarErro(error);
    }
}

function renderAlunos() {
    const tbody = $("students-table");
    if (!state.alunos.length) {
        tbody.innerHTML = '<tr><td colspan="4" class="empty">Nenhum aluno cadastrado.</td></tr>';
        return;
    }
    tbody.innerHTML = state.alunos.map((aluno) => {
        const matricula = matriculaDoAluno(aluno);
        const pessoa = pessoaDoAluno(aluno);
        return `<tr>
      <td>${escapeHtml(matricula ?? "—")}</td>
      <td>${escapeHtml(pessoaNome(pessoa))}</td>
      <td>${escapeHtml(pessoaCpf(pessoa))}</td>
      <td>
        <button class="button button-secondary button-small" data-action="grades" data-id="${escapeHtml(matricula)}">Ver notas</button>
        <button class="button button-danger button-small" data-action="delete-student" data-id="${escapeHtml(matricula)}">Excluir</button>
      </td>
    </tr>`;
    }).join("");
}

async function carregarProfessores() {
    $("teachers-table").innerHTML = '<tr><td colspan="5" class="empty">Carregando...</td></tr>';
    try {
        state.professores = await buscarProfessores();
        renderProfessores();
    } catch (error) {
        $("teachers-table").innerHTML = `<tr><td colspan="5" class="empty">${escapeHtml(error.message)}</td></tr>`;
        tratarErro(error);
    }
}

function renderProfessores() {
    const tbody = $("teachers-table");
    if (!state.professores.length) {
        tbody.innerHTML = '<tr><td colspan="5" class="empty">Nenhum professor cadastrado.</td></tr>';
        return;
    }
    tbody.innerHTML = state.professores.map((professor) => {
        const matricula = matriculaDoProfessor(professor);
        const pessoa = pessoaDoProfessor(professor);
        return `<tr>
      <td>${escapeHtml(matricula ?? "—")}</td>
      <td>${escapeHtml(pessoaNome(pessoa))}</td>
      <td>${escapeHtml(pessoaCpf(pessoa))}</td>
      <td>${money(professor.salario ?? professor.Salario)}</td>
      <td><button class="button button-danger button-small" data-action="delete-teacher" data-id="${escapeHtml(matricula)}">Excluir</button></td>
    </tr>`;
    }).join("");
}

async function abrirBoletim(matricula) {
    state.alunoSelecionado = Number(matricula);
    const aluno = state.alunos.find((item) => Number(matriculaDoAluno(item)) === state.alunoSelecionado);
    const nome = pessoaNome(pessoaDoAluno(aluno));
    $("selected-student-title").textContent = `Notas de ${nome} · matrícula ${matricula}`;
    $("student-details").hidden = false;
    $("report-table").innerHTML = '<tr><td colspan="5" class="empty">Carregando notas...</td></tr>';
    $("grades-table").innerHTML = '<tr><td colspan="4" class="empty">Carregando notas...</td></tr>';

    try {
        state.notas = await buscarNotas();
        renderBoletim();
        renderNotas();
    } catch (error) {
        tratarErro(error);
        $("report-table").innerHTML = `<tr><td colspan="5" class="empty">${escapeHtml(error.message)}</td></tr>`;
    }
}

function notasDoAluno() {
    return state.notas.filter((nota) => matriculaDoVinculo(nota) !== null &&
        Number(matriculaDoVinculo(nota)) === Number(state.alunoSelecionado));
}

function media(values) {
    return values.length ? values.reduce((sum, value) => sum + value, 0) / values.length : null;
}

function renderBoletim() {
    const grades = notasDoAluno();
    if (!grades.length) {
        $("report-table").innerHTML = '<tr><td colspan="5" class="empty">Nenhuma nota encontrada para este aluno.</td></tr>';
        return;
    }
    const rows = MATERIAS.map((materia, index) => {
        const byUnit = [1, 2, 3].map((unit) =>
            grades.filter((grade) => materiaDaNota(grade) === index && unidadeDaNota(grade) === unit)
                .map(valorDaNota)
        );
        const unitAverages = byUnit.map(media);
        const overall = media(unitAverages.filter((value) => value !== null));
        if (overall === null) return "";
        return `<tr><td>${materia}</td>
      ${unitAverages.map((value) => `<td>${value === null ? "—" : value.toFixed(1)}</td>`).join("")}
      <td><strong>${overall.toFixed(1)}</strong></td></tr>`;
    }).filter(Boolean).join("");
    $("report-table").innerHTML = rows || '<tr><td colspan="5" class="empty">Nenhuma nota para montar o boletim.</td></tr>';
}

function renderNotas() {
    const grades = notasDoAluno().filter((nota) => {
        const subjectOk = state.filtroMateria === "" || materiaDaNota(nota) === Number(state.filtroMateria);
        const unitOk = state.filtroUnidade === "" || unidadeDaNota(nota) === Number(state.filtroUnidade);
        return subjectOk && unitOk;
    });
    $("grades-table").innerHTML = grades.length ? grades.map((nota) => {
        const subjectIndex = materiaDaNota(nota);
        const id = idDaNota(nota);
        return `<tr>
      <td>${escapeHtml(subjectIndex >= 0 ? MATERIAS[subjectIndex] : "Matéria " + (nota.materia ?? nota.Materia))}</td>
      <td>${escapeHtml(unidadeDaNota(nota))}ª</td>
      <td>${escapeHtml(valorDaNota(nota))}</td>
      <td><button class="button button-danger button-small" data-action="delete-grade" data-id="${escapeHtml(id)}">Excluir</button></td>
    </tr>`;
    }).join("") : '<tr><td colspan="4" class="empty">Nenhuma nota encontrada para este aluno/filtro.</td></tr>';
}

$("login-form").addEventListener("submit", async (event) => {
    event.preventDefault();
    const loginBtn = $("login-button");
    const registerBtn = $("register-button");
    loginBtn.disabled = true;
    registerBtn.disabled = true;
    showAuthMessage("Autenticando...", "");

    try {
        await loginUsuario({
            nomeUsuario: $("auth-usuario").value,
            senha: $("auth-senha").value
        });
        $("login-form").reset();
        showAuthMessage("");
        showApplication(true);
        setView("cadastro");
        showMessage("Login realizado com sucesso.", "success");
    } catch (error) {
        showAuthMessage(error.message, "error");
    } finally {
        loginBtn.disabled = false;
        registerBtn.disabled = false;
    }
});

$("register-button").addEventListener("click", async () => {
    const loginBtn = $("login-button");
    const registerBtn = $("register-button");
    loginBtn.disabled = true;
    registerBtn.disabled = true;
    showAuthMessage("Cadastrando usuário...", "");

    try {
        await cadastrarUsuario({
            nomeUsuario: $("auth-usuario").value,
            senha: $("auth-senha").value
        });
        showAuthMessage("Usuário cadastrado com sucesso! Agora clique em Entrar.", "success");
    } catch (error) {
        showAuthMessage(error.message, "error");
    } finally {
        loginBtn.disabled = false;
        registerBtn.disabled = false;
    }
});

$("logout-button").addEventListener("click", () => {
    logout();
    state.alunos = [];
    state.professores = [];
    state.notas = [];
    state.alunoSelecionado = null;
    showApplication(false);
    showAuthMessage("Você saiu do sistema.", "success");
});

$("main-nav").addEventListener("click", (event) => {
    const button = event.target.closest("[data-view]");
    if (button) setView(button.dataset.view);
});

$("refresh-button").addEventListener("click", () => {
    if (state.view === "alunos") carregarAlunos();
    else if (state.view === "professores") carregarProfessores();
    else showMessage("Os formulários estão prontos para novos cadastros.", "success");
});

$("student-form").addEventListener("submit", async (event) => {
    event.preventDefault();
    const formEl = event.currentTarget;
    const form = new FormData(formEl);
    const cpf = String(form.get("cpf") || "").trim();
    if (!/^\d+$/.test(cpf)) return showMessage("Informe o CPF somente com números.", "error");

    try {
        await cadastrarAluno({
            matricula: form.get("matricula"),
            cpf,
            nome: form.get("nome"),
            nascimento: form.get("nascimento")
        });
        showMessage("Aluno cadastrado com sucesso.", "success");
        formEl.reset();
    } catch (error) {
        tratarErro(error);
    }
});

$("teacher-form").addEventListener("submit", async (event) => {
    event.preventDefault();
    const formEl = event.currentTarget;
    const form = new FormData(formEl);
    const cpf = String(form.get("cpf") || "").trim();
    if (!/^\d+$/.test(cpf)) return showMessage("Informe o CPF somente com números.", "error");

    try {
        await cadastrarProfessor({
            matricula: form.get("matricula"),
            cpf,
            nome: form.get("nome"),
            nascimento: form.get("nascimento"),
            salario: form.get("salario")
        });
        showMessage("Professor cadastrado com sucesso.", "success");
        formEl.reset();
    } catch (error) {
        tratarErro(error);
    }
});

$("students-table").addEventListener("click", async (event) => {
    const button = event.target.closest("[data-action]");
    if (!button) return;
    const id = button.dataset.id;
    if (button.dataset.action === "grades") {
        await abrirBoletim(id);
    } else if (button.dataset.action === "delete-student") {
        if (!confirm(`Deseja excluir o aluno de matrícula ${id}?`)) return;
        await executar(async () => {
            await excluirAluno(id);
            await carregarAlunos();
            $("student-details").hidden = true;
        }, "Aluno excluído.");
    }
});

$("teachers-table").addEventListener("click", async (event) => {
    const button = event.target.closest('[data-action="delete-teacher"]');
    if (!button) return;
    const id = button.dataset.id;
    if (!confirm(`Deseja excluir o professor de matrícula ${id}?`)) return;
    await executar(async () => {
        await excluirProfessor(id);
        await carregarProfessores();
    }, "Professor excluído.");
});

$("close-student-details").addEventListener("click", () => {
    $("student-details").hidden = true;
    state.alunoSelecionado = null;
});

$("grade-filter-subject").addEventListener("change", (event) => {
    state.filtroMateria = event.target.value;
    renderNotas();
});

$("grade-filter-unit").addEventListener("change", (event) => {
    state.filtroUnidade = event.target.value;
    renderNotas();
});

$("grade-form").addEventListener("submit", async (event) => {
    event.preventDefault();
    if (!state.alunoSelecionado) return showMessage("Selecione um aluno antes de lançar uma nota.", "error");
    const form = new FormData(event.currentTarget);
    await executar(async () => {
        await cadastrarNota({
            matriculaAluno: state.alunoSelecionado,
            materia: form.get("materia"),
            unidade: form.get("unidade"),
            valor: form.get("valor")
        });
        state.notas = await buscarNotas();
        renderBoletim();
        renderNotas();
    }, "Nota lançada com sucesso.");
    event.currentTarget.reset();
});

$("grades-table").addEventListener("click", async (event) => {
    const button = event.target.closest('[data-action="delete-grade"]');
    if (!button) return;
    const id = button.dataset.id;
    if (!id || id === "null") {
        showMessage("A API não retornou o ID desta nota para exclusão.", "error");
        return;
    }
    if (!confirm(`Deseja excluir a nota ${id}?`)) return;
    await executar(async () => {
        await excluirNota(id);
        state.notas = await buscarNotas();
        renderBoletim();
        renderNotas();
    }, "Nota excluída.");
});

async function inicializar() {
    if (!isAuthenticated()) {
        showApplication(false);
        return;
    }
    showApplication(false);
    showAuthMessage("Verificando sessão...", "");
    try {
        const valid = await validarSessaoSalva();
        if (valid) {
            showAuthMessage("");
            showApplication(true);
            setView("cadastro");
        } else {
            showAuthMessage("Sua sessão expirou. Faça login novamente.", "error");
        }
    } catch (error) {
        showAuthMessage(error.message, "error");
    }
}

inicializar();