# IA generativa — prompts para reproduzir o fluxo

O exemplo foi preparado com auxílio do ChatGPT. Os prompts abaixo são instruções sugeridas para reprodução, não uma transcrição de interações já realizadas pelo grupo.

## 1. Refinar a especificação
> Analise spec.md. Liste ambiguidades e casos de borda. Não implemente nada. Não acrescente regras de negócio sem aprovação humana.

## 2. Planejar
> Com base em spec.md, proponha um plano para C#/.NET 10, console, sem dependências externas, separando cálculo e interface. Mapeie os critérios de aceitação para testes. Não altere as regras.

## 3. Implementar
> Use spec.md, plan.md e tasks.md como contexto. Implemente as políticas, a calculadora e o executor de testes conforme plan.md. Use decimal, priorize cliente premium, não acumule descontos, arredonde com AwayFromZero. Não adicione funcionalidades fora do escopo. Explique como cada RN e CA foi atendido.

## 4. Revisar
> Compare o código aos critérios CA01–CA09. Identifique desvios e explique as correções propostas. Não declare testes aprovados sem evidência de execução. Verifique as entradas inválidas.

## Sugestão de gravação
Mostre spec.md e envie o prompt 4 com os arquivos relevantes para uma IA. Examine o retorno e compare com o código. Execute os testes localmente. Não mostre credenciais ou dados privados.

## 5. Refatoração orientada pela especificação
> Preserve integralmente spec.md e CA01–CA09. Refatore o código para nomes expressivos, métodos pequenos, responsabilidades separadas e SOLID. Use políticas de desconto substituíveis e injeção de dependência manual, sem criar dependências externas. Atualize plan.md e tasks.md. Acrescente testes que comprovem a substituição de uma política sem modificar a calculadora. Não afirme que o código foi executado sem evidência.

Este prompt é uma proposta de reprodução da revisão; a solicitação real do usuário foi aplicar Clean Code e SOLID ao projeto original. A IA auxiliou a refatoração; a validação humana e a execução local permanecem necessárias.
