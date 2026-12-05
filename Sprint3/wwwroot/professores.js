import { apiRequest, asArray } from "./api.js";

export async function buscarProfessores() {
  return asArray(await apiRequest("/api/Professor/BuscarProfessores"));
}

export async function cadastrarProfessor({ matricula, cpf, nome, nascimento, salario }) {
  const body = {
    matriculaProfessor: Number(matricula),
    salario: Number(salario),
    cpf: {
      cpf: Number(cpf),
      nome: String(nome).trim(),
      datadeNascimento: nascimento
    }
  };

  return apiRequest("/api/Professor/AdicionarProfessor", {
    method: "POST",
    body: JSON.stringify(body)
  });
}

export async function excluirProfessor(matricula) {
  return apiRequest(`/api/Professor/ExcluirProfessor/${encodeURIComponent(matricula)}`, {
    method: "DELETE"
  });
}

export function matriculaDoProfessor(professor) {
  return professor?.matriculaProfessor ?? professor?.MatriculaProfessor ?? null;
}

export function pessoaDoProfessor(professor) {
  return professor?.cpf ?? professor?.CPF ?? professor?.pessoa ?? professor?.Pessoa ?? null;
}
