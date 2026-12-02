# Plano técnico — revisão 2 (Clean Code e SOLID)

A especificação funcional `spec.md` v1 permanece inalterada. A revisão modifica somente a organização técnica.

1. Manter a solução console .NET 10 sem pacotes externos.
2. Representar a categoria por `CategoriaCliente` e o retorno por `Resultado`.
3. Definir `IPoliticaDesconto.ObterTaxa(decimal subtotal)`; implementar estratégias Comum e Premium. Cada política recebe subtotal válido e retorna taxa no intervalo [0, 1].
4. Injetar o mapeamento categoria → política em `CalculadoraDesconto`. Validar subtotal (RN01), selecionar exatamente uma política (RN02–RN04) e arredondar o desconto antes de calcular o total (RN05).
5. Centralizar a composição em `ConfiguracaoDescontos`; manter `Program.cs` como ponto de entrada. `InterfaceConsole` recebe calculadora, leitor e escritor e trata interação pt-BR.
6. Manter os nove testes CA01–CA09 e adicionar seis testes EX01–EX06 para substituição de política, contrato, casos de borda, configuração e interação de console.
7. Compilar, executar os testes, conferir as entradas manualmente e revisar com o grupo. Não declarar aprovação sem execução.

A aplicação é determinística; IA auxilia o desenvolvimento, não decide os descontos. A refatoração usa Strategy e injeção de dependência manual; não exige contêiner de DI.
