import { apiRequest, asArray } from "./api.js";

export const MATERIAS = [
  "Matemática", "Português", "História", "Geografia", "Biologia",
  "Química", "Física", "Filosofia", "Sociologia", "Artes"
];

export async function buscarNotas() {
  return asArray(await apiRequest("/api/Nota/BuscarNotas"));
}

export async function cadastrarNota({ matriculaAluno, materia, unidade, valor }) {
  // Materias é um enum no backend e, na configuração atual, é serializado como inteiro:
  // 0=Matematica, 1=Portugues, ... 9=Artes.
  const body = {
    unidade: Number(unidade),
    materia: Number(materia),
    valor_Nota: Number(valor),
    matriculaAluno: {
      matriculaAluno: Number(matriculaAluno)
    }
  };

  return apiRequest("/api/Nota/AdicionarNota", {
    method: "POST",
    body: JSON.stringify(body)
  });
}

export async function excluirNota(id) {
  return apiRequest(`/api/Nota/ExcluirNota/${encodeURIComponent(id)}`, {
    method: "DELETE"
  });
}

export function idDaNota(nota) {
  return nota?.id ?? nota?.Id ?? null;
}

export function matriculaDoVinculo(nota) {
  const aluno = nota?.matriculaAluno ?? nota?.MatriculaAluno;
  return aluno?.matriculaAluno ?? aluno?.MatriculaAluno ?? nota?.matriculaAluno1 ?? null;
}

export function materiaDaNota(nota) {
  const value = nota?.materia ?? nota?.Materia;
  const index = Number(value);
  return Number.isInteger(index) && MATERIAS[index] ? index : -1;
}

export function unidadeDaNota(nota) {
  return Number(nota?.unidade ?? nota?.Unidade ?? 0);
}

export function valorDaNota(nota) {
  return Number(nota?.valor_Nota ?? nota?.Valor_Nota ?? nota?.valorNota ?? 0);
}
