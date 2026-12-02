# Refatoração do exemplo SDD

## Antes e depois

Antes: `CalculadoraDesconto.Calcular(decimal subtotal, bool premium)` era estático; validava o subtotal, escolhia a taxa por ternário encadeado e calculava o desconto. O console ficava diretamente em Program.cs. Era uma solução pequena, válida e simples, não um exemplo de código necessariamente ruim.

Depois: `CalculadoraDesconto.Calcular(decimal subtotal, CategoriaCliente categoria)` é um método de instância. A calculadora recebe políticas por construtor. Cada política conhece somente sua regra de taxa. `InterfaceConsole` cuida da interação, `ConfiguracaoDescontos` registra as políticas e `Program` inicia o modo normal ou o executor de testes.

A categoria Premium é mapeada exclusivamente à política Premium; o cálculo não combina políticas. RN01–RN05 e CA01–CA09 permanecem iguais. Não foi adicionada nenhuma nova categoria em produção.

## Cinco princípios SOLID na prática

| Princípio | Demonstração | Limite |
|---|---|---|
| SRP — responsabilidade única | Uma mudança de taxa comum afeta sua política; mudança de apresentação afeta o console | A calculadora mantém operações coesas de cálculo, sem separar cada linha em uma classe |
| OCP — aberto/fechado | Outra implementação de IPoliticaDesconto pode ser injetada sem mudar Calcular | Novas categorias ainda requerem enum, registro e possivelmente alteração de interface e especificação |
| LSP — substituição de Liskov | Implementações respeitam o contrato: entrada válida, taxa entre zero e um, sem exceções indevidas. EX01 troca a estratégia por uma política de teste | Um teste não prova substituibilidade universal; EX02 mostra uma violação detectada |
| ISP — segregação de interfaces | IPoliticaDesconto tem uma operação, ObterTaxa | Não há motivo para interfaces artificiais de cadastro ou pagamento |
| DIP — inversão de dependência | O cálculo depende de IPoliticaDesconto; a configuração injeta as classes concretas | Program/composição conhece concretos por necessidade; não há contêiner DI |

## Clean Code

- `CategoriaCliente.Premium` torna explícito o sentido da chamada.
- `SubtotalMinimo` e `TaxaDesconto` nomeiam constantes de negócio.
- `ValidarSubtotal` e `ExibirCalculo` descrevem ações específicas.
- `Resultado` é um record imutável; facilita comparação em testes.
- Evitar comentários que apenas repetem a instrução; manter o contrato da interface e decisões relevantes.
- Os casos de teste têm nomes vinculados a CA e EX. O executor não fixa manualmente a contagem.

O padrão Strategy e a injeção manual foram escolhidos para fins didáticos. Em um sistema muito pequeno, o ternário original pode ser suficiente; separar estratégias compensa quando há evolução de regras ou necessidade de substituição/teste. Não foram introduzidos banco, contêiner DI ou camadas artificiais.

## Rastreabilidade e testes

| RN | Implementação | Testes |
|---|---|---|
| RN01 | CalculadoraDesconto.ValidarSubtotal | CA06, CA07, CA08, EX04 |
| RN02 | PoliticaDescontoPremium | CA03, CA04, EX03 |
| RN03 | PoliticaDescontoComum | CA01, CA02, CA06, CA09 |
| RN04 | ConfiguracaoDescontos + seleção de uma política em Calcular | CA04 |
| RN05 | CalculadoraDesconto.Calcular | CA05 e demais cálculos |

EX01–EX06 complementam os critérios sem modificar a especificação. Resultados esperados, não executados neste ambiente.

## Sugestão para o vídeo da dupla

- Pessoa 1: teoria de SDD, IA, vantagens/limitações, spec.md, plan.md, tasks.md; destacar a mudança de projeto sem alteração de requisitos.
- Pessoa 2: mostrar IPoliticaDesconto, as duas estratégias, ConfiguracaoDescontos, CalculadoraDesconto e TestesAceitacao; executar os testes e explicar EX01. Encerrar com limites da abordagem e validação humana.

Os slides e o roteiro originais não foram editados nesta entrega. O slide 9 (árvore de arquivos), o slide 11 (trecho de código) e a explicação correspondente no roteiro devem ser atualizados para refletir a nova estrutura. No slide de execução, mostrar também os seis testes adicionais. A especificação e a parte teórica continuam válidas.
