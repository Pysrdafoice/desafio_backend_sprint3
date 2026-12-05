// A API enviada contém SalaService e SalaRepository, mas não contém SalaController.
// Por isso não existe uma rota HTTP real para consultar salas neste momento.
export function salaApiDisponivel() {
  return false;
}

export const salaAviso =
  "A consulta de salas depende da criação de um SalaController e de endpoints para listar as salas e seus alunos.";
