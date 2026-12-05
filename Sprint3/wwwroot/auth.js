import { apiRequest, ApiError, getToken, getUser, saveSession, clearSession } from "./api.js";

export function isAuthenticated() {
    return Boolean(getToken());
}

export function getLoggedUser() {
    return getUser();
}

export function logout() {
    clearSession();
}

export async function cadastrarUsuario({ nomeUsuario, senha }) {
    const usuario = String(nomeUsuario || "").trim();
    const pass = String(senha || "").trim();

    if (!usuario || !pass) {
        throw new Error("Preencha usuário e senha para se cadastrar.");
    }

    return apiRequest("/api/Auth/cadastro", {
        method: "POST",
        body: JSON.stringify({ nomeUsuario: usuario, senha: pass })
    });
}

export async function loginUsuario({ nomeUsuario, senha }) {
    const usuario = String(nomeUsuario || "").trim();
    const pass = String(senha || "").trim();

    if (!usuario || !pass) {
        throw new Error("Preencha usuário e senha para entrar.");
    }

    const dados = await apiRequest("/api/Auth/login", {
        method: "POST",
        body: JSON.stringify({ nomeUsuario: usuario, senha: pass })
    });

    if (!dados?.token) {
        throw new Error("A API não retornou um token de acesso válido.");
    }

    saveSession(dados.token, dados.usuario || usuario);
    return dados;
}

export async function validarSessaoSalva() {
    if (!isAuthenticated()) return false;

    try {
        await apiRequest("/api/Aluno/BuscarAlunos");
        return true;
    } catch (error) {
        if (error instanceof ApiError && error.status === 401) {
            clearSession();
            return false;
        }
        throw error;
    }
}