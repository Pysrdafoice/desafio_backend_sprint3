# Sistema Acadêmico — Frontend

Frontend separado em HTML, CSS e JavaScript, preparado para o projeto `Sprint3` enviado.

## 1. Arquivos

Todos os arquivos ficam na mesma pasta, sem subpastas:

- `index.html` — estrutura das telas.
- `style.css` — aparência e responsividade.
- `api.js` — endereço da API, armazenamento do JWT e chamadas HTTP.
- `auth.js` — validação do JWT por uma rota protegida.
- `app.js` — navegação, eventos e renderização.
- `alunos.js` — operações de aluno.
- `professores.js` — operações de professor.
- `notas.js` — operações de nota.
- `salas.js` — aviso sobre a rota de salas ainda inexistente.

## 2. Como testar no VS Code

1. Extraia a pasta `SistemaAcademico_Frontend`.
2. Abra essa pasta no VS Code.
3. Instale/ative a extensão **Live Server**, se ainda não tiver.
4. Clique com o botão direito em `index.html` e escolha **Open with Live Server**.
5. Inicie a API pelo perfil HTTP do projeto, em `http://localhost:5168`.
6. No Swagger, faça `POST /api/Auth/login`, copie somente o valor do campo `token` e cole na tela do frontend.
7. Clique em **Validar token e conectar**.

O token fica no `localStorage` com a chave `sistemaAcademico.jwt`. O botão **Sair** remove esse token. A API atual gera tokens com validade de duas horas; quando expirar, o frontend recebe 401 e pede um novo token.

## 3. CORS necessário no backend

O `Program.cs` do ZIP não configura CORS. Como o Live Server e a API estão em origens diferentes, adicione a política abaixo ao `Program.cs`.

**Antes de `var app = builder.Build();`:**

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendLocal", policy =>
    {
        policy
            .WithOrigins(
                "http://127.0.0.1:5500",
                "http://localhost:5500"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
```

**Depois de `app.UseStaticFiles();` e antes de `app.UseAuthentication();`:**

```csharp
app.UseCors("FrontendLocal");
```

Se o Live Server iniciar em outra porta, substitua `5500` pela porta que aparecer no navegador. Não use `AllowAnyOrigin()` como solução geral.

## 4. Rotas usadas

As rotas abaixo foram conferidas nos Controllers do `Sprint3.zip`:

| Operação | Método e rota |
|---|---|
| Validar JWT | `GET /api/Aluno/BuscarAlunos` |
| Listar alunos | `GET /api/Aluno/BuscarAlunos` |
| Cadastrar aluno | `POST /api/Aluno/AdicionarAluno` |
| Excluir aluno | `DELETE /api/Aluno/ExcluirAluno/{matriculaAlunodto}` |
| Listar professores | `GET /api/Professor/BuscarProfessores` |
| Cadastrar professor | `POST /api/Professor/AdicionarProfessor` |
| Excluir professor | `DELETE /api/Professor/ExcluirProfessor/{matriculaProfessor}` |
| Listar notas | `GET /api/Nota/BuscarNotas` |
| Cadastrar nota | `POST /api/Nota/AdicionarNota` |
| Excluir nota | `DELETE /api/Nota/ExcluirNota/{idNota}` |

## 5. Pontos do backend que impedem a reprodução completa do protótipo

Estes pontos foram identificados diretamente no código do ZIP; não foram alterados pelo frontend.

1. **Salas:** há `SalaService` e `SalaRepository`, mas não há `SalaController`. Portanto, não existe endpoint HTTP para consultar salas.
2. **Vínculo aluno-sala:** `Aluno` e `AlunoDto` não têm propriedade de sala. A tela não envia esse dado.
3. **Dados de Pessoa nas listagens:** `AlunoRepository.BuscarAlunos()` e `ProfessorRepository.BuscarProfessores()` usam `ToListAsync()` sem `Include` da navegação `CPF/Pessoa`. Assim, o nome e CPF podem não vir nas respostas. A tela mostra um aviso/fallback quando isso ocorrer.
4. **Matérias do professor:** `Professor` e `ProfessorDto` não têm uma coleção de matérias. O frontend não pode salvar as matérias que o professor ensina.
5. **Professor responsável pela nota:** `Nota` não possui propriedade de professor. O protótipo exibe essa informação, mas a API atual não consegue persistir esse vínculo.
6. **Vínculo da nota com aluno:** `Nota` possui a navegação `MatriculaAluno`, e a migração criou a coluna `MatriculaAluno1`. O repositório de notas não usa `Include(n => n.MatriculaAluno)` na consulta. Além disso, o POST recebe a entidade `Nota` diretamente; o vínculo precisa ser conferido/ajustado no backend para evitar que o Entity Framework tente inserir um novo aluno ao receber uma entidade aninhada.
7. **CPF:** `Pessoa.CPF` é `int`. Isso pode remover zeros à esquerda e não é o tipo adequado para preservar os 11 dígitos de um CPF. O frontend envia número porque o modelo atual exige `int`; recomendo alterar o backend para `string` e alinhar a chave estrangeira/migração.
8. **Matrícula:** os DTOs atuais exigem que a matrícula seja informada. O frontend não gera matrícula automaticamente.

## 6. JSONs enviados conforme os DTOs atuais

### Aluno

```json
{
  "matriculaAluno": 2025001,
  "pessoa": {
    "cpf": 11122233344,
    "nome": "Ana Souza",
    "datadeNascimento": "2008-03-12"
  }
}
```

### Professor

```json
{
  "matriculaProfessor": 101,
  "salario": 4500,
  "cpf": {
    "cpf": 44455566677,
    "nome": "Marcos Pereira",
    "datadeNascimento": "1985-05-10"
  }
}
```

### Nota

O enum `Materias` está sendo enviado como número: `0=Matematica`, `1=Portugues`, `2=Historia`, `3=Geografia`, `4=Biologia`, `5=Quimica`, `6=Fisica`, `7=Filosofia`, `8=Sociologia`, `9=Artes`.

```json
{
  "unidade": 1,
  "materia": 0,
  "valor_Nota": 8.5,
  "matriculaAluno": {
    "matriculaAluno": 2025001
  }
}
```

O cadastro de nota deve ser testado com atenção por causa do vínculo de entidade descrito no item 6.

## 7. Respostas HTTP

- **200/201/204:** operação concluída.
- **401:** token inválido ou expirado. O frontend remove o token e solicita outro.
- **403:** a API recusou a operação por autorização. O frontend mantém o token e informa o bloqueio.
- **CORS/rede:** verifique se a API está ativa, se a origem/porta do Live Server está liberada e se o endereço está correto em `api.js`.

## 8. Publicar em wwwroot

Quando terminar os testes, copie os arquivos desta pasta para `wwwroot` do projeto ASP.NET Core. Mantenha todos no mesmo nível. O `Program.cs` já contém `UseDefaultFiles()` e `UseStaticFiles()` no ZIP enviado.

Ao servir a página pela própria API, o frontend detecta a porta `5168` ou `7151` e usa a origem atual. Nesse cenário, a chamada é same-origin e a configuração CORS para o Live Server deixa de ser necessária para essa origem.
