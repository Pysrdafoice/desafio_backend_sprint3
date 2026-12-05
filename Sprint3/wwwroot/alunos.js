import { apiRequest, asArray } from "./api.js";

export async function buscarAlunos() {
  return asArray(await apiRequest("/api/Aluno/BuscarAlunos"));
}

export async function cadastrarAluno({ matricula, cpf, nome, nascimento }) {
  const body = {
    matriculaAluno: Number(matricula),
    pessoa: {
      cpf: Number(cpf),
      nome: String(nome).trim(),
      datadeNascimento: nascimento
    }
  };

  return apiRequest("/api/Aluno/AdicionarAluno", {
    method: "POST",
    body: JSON.stringify(body)
  });
}

export async function excluirAluno(matricula) {
  return apiRequest(`/api/Aluno/ExcluirAluno/${encodeURIComponent(matricula)}`, {
    method: "DELETE"
  });
}

export function matriculaDoAluno(aluno) {
  return aluno?.matriculaAluno ?? aluno?.MatriculaAluno ?? aluno?.matricula ?? null;
}

export function pessoaDoAluno(aluno) {
  return aluno?.pessoa ?? aluno?.Pessoa ?? aluno?.cpf ?? aluno?.CPF ?? null;
}
