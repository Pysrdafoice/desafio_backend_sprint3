const API_DEFAULT = "http://localhost:5168";
const TOKEN_KEY = "token";
const USER_KEY = "usuario";

export const API_BASE_URL =
    ["5168", "7151"].includes(window.location.port)
        ? window.location.origin
        : API_DEFAULT;

export function getToken() {
    return localStorage.getItem(TOKEN_KEY) || "";
}

export function getUser() {
    return localStorage.getItem(USER_KEY) || "";
}

export function saveSession(token, usuario) {
    localStorage.setItem(TOKEN_KEY, token);
    if (usuario) localStorage.setItem(USER_KEY, usuario);
}

export function clearSession() {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
}

export class ApiError extends Error {
    constructor(message, status, payload = null) {
        super(message);
        this.name = "ApiError";
        this.status = status;
        this.payload = payload;
    }
}

async function readResponse(response) {
    const raw = await response.text();
    if (!raw) return null;

    try {
        return JSON.parse(raw);
    } catch {
        return raw;
    }
}

export async function apiRequest(path, options = {}) {
    const token = getToken();
    const headers = new Headers(options.headers || {});
    headers.set("Accept", "application/json");

    if (options.body !== undefined && !(options.body instanceof FormData)) {
        headers.set("Content-Type", "application/json");
    }
    if (token) headers.set("Authorization", `Bearer ${token}`);

    let response;
    try {
        response = await fetch(`${API_BASE_URL}${path}`, {
            ...options,
            headers,
        });
    } catch (error) {
        throw new ApiError(
            `Não foi possível acessar a API em ${API_BASE_URL}. Verifique se o servidor está rodando. Detalhe: ${error.message}`,
            0
        );
    }

    const payload = await readResponse(response);
    if (!response.ok) {
        let detail =
            typeof payload === "string"
                ? payload
                : payload?.erro || payload?.message || payload?.title || `HTTP ${response.status}`;

        if (payload?.errors && typeof payload.errors === "object") {
            const validationMessages = Object.entries(payload.errors)
                .flatMap(([campo, msgs]) => msgs.map((m) => `${campo}: ${m}`));
            if (validationMessages.length) {
                detail = validationMessages.join(" | ");
            }
        }

        throw new ApiError(detail, response.status, payload);
    }

    return payload;
}

export function asArray(payload) {
    if (Array.isArray(payload)) return payload;
    if (Array.isArray(payload?.$values)) return payload.$values;
    if (Array.isArray(payload?.data)) return payload.data;
    return [];
}