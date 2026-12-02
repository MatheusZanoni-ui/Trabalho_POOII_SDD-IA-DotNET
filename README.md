# Loja.Descontos — SDD, Clean Code e SOLID

Projeto didático do tema 8 da UVV, inspirado no GitHub Spec Kit sem instalar a ferramenta. IA generativa auxiliou a elaboração e a refatoração; não há chamada à IA durante a execução. A especificação de negócio v1 está preservada.

## Executar no Visual Studio

1. Extraia o ZIP em uma pasta de trabalho. Instale o SDK .NET 10 e Visual Studio compatível.
2. Abra `Loja.Descontos.sln` e selecione Loja.Descontos como projeto de inicialização, se necessário.
3. Ctrl+F5 abre o console. Exemplos: `200,00` + `n` → R$ 190,00; `200,00` + `s` → R$ 180,00; `199,99` + `n` → R$ 199,99.
4. No terminal, na raiz da solução:

```sh
dotnet --version
dotnet build Loja.Descontos.sln
dotnet run --project src/Loja.Descontos -- --test
dotnet run --project src/Loja.Descontos
```

Resultado esperado: `9/9 testes passaram.` e `6/6 testes adicionais passaram.` (saída 0). Executor didático sem pacotes externos; não é MSTest nem xUnit. O SDK não está disponível no ambiente de elaboração, portanto a versão refatorada precisa ser compilada e executada localmente. O erro de política de segurança do Windows observado na versão anterior não é corrigido por esta mudança de código.

## Estrutura

```text
SDD-Loja/
  Loja.Descontos.sln
  specs/                      # spec, plan, tasks, prompts
  src/Loja.Descontos/
    Program.cs                # ponto de entrada
    ConfiguracaoDescontos.cs   # composição de dependências
    InterfaceConsole.cs        # entrada e saída
    CalculadoraDesconto.cs     # validação, seleção e cálculo
    CategoriaCliente.cs
    Resultado.cs
    Politicas/                 # contrato e estratégias
    Testes.cs                  # executor
    TestesInternos/            # casos, verificações e testes
  docs/                       # explicação da refatoração
  .gitignore
```

## Clean Code e SOLID

- SRP: interface de console, composição, cálculo, políticas e testes possuem responsabilidades distintas.
- OCP: o núcleo de cálculo aceita novas políticas sem alterar seu algoritmo. Novas categorias ainda exigem atualizar o enum, a composição e a entrada, além da especificação.
- LSP: políticas compartilham contrato de taxa [0, 1] para subtotal válido; EX01 verifica a substituição por uma política de teste. EX02 verifica a rejeição de uma taxa inválida.
- ISP: a interface de política contém somente `ObterTaxa`, sem operações que as implementações não precisam.
- DIP: a calculadora recebe políticas por abstração (`IPoliticaDesconto`), sem instanciá-las. A composição fornece as implementações. Não é necessário criar uma interface para cada classe.

Nomes expressivos, enum em vez de bool ambíguo na API de cálculo, constantes nomeadas, funções focadas, retorno imutável e ausência de duplicação desnecessária. Veja `docs/refatoracao.md` para exemplos e limitações.

## Experimento SDD

Em uma branch, altere RN03 de R$ 200 para R$ 150. Atualize CA01 para 5%, desconto R$ 10,00 e total R$ 189,99; acrescente casos de fronteira 149,99 e 150,00. Execute os testes antes de mudar a implementação e observe as falhas. Altere `SubtotalMinimo` em `PoliticaDescontoComum.cs`, execute novamente e revise a coerência. O executor calcula o número de casos automaticamente. Não altere a regra premium.

## Referências
- https://github.github.com/spec-kit/
- https://developer.microsoft.com/blog/spec-driven-development-spec-kit/
- https://learn.microsoft.com/pt-br/dotnet/core/testing/unit-testing-with-mstest
