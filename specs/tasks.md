# Tarefas e rastreabilidade — revisão 2

| Tarefa | Arquivo(s) | Rastreabilidade |
|---|---|---|
| T01 — solução e projeto | .sln, .csproj | .NET 10 |
| T02 — modelar categoria e retorno | CategoriaCliente.cs, Resultado.cs | RN02–RN04, RN05 |
| T03 — estratégias de taxa | Politicas/*.cs | RN02, RN03 |
| T04 — seleção, validação e cálculo | CalculadoraDesconto.cs, ConfiguracaoDescontos.cs | RN01, RN04, RN05 |
| T05 — interface | InterfaceConsole.cs, Program.cs | Entrada e saída pt-BR |
| T06 — executor e testes | Testes.cs, TestesInternos/*.cs | CA01–CA09, EX01–EX06 |
| T07 — validação local | dotnet build; dotnet run --project src/Loja.Descontos -- --test | Todos |
| T08 — revisão humana | spec.md, código, resultados | Todos |

T01–T06 implementadas na refatoração. T07–T08 pendentes de execução e revisão pelo grupo. Resultado esperado: 9/9 critérios e 6/6 testes adicionais, código de saída 0.
