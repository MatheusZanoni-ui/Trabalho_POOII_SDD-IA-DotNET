# Especificação — cálculo de descontos (v1)

## Objetivo
Como operador de uma loja, quero calcular o desconto de uma compra de acordo com o subtotal e a categoria do cliente, para obter o valor final de forma consistente.

## Escopo
Aplicação de console; entrada: subtotal em BRL e indicador premium; saída: taxa, desconto e total. Sem banco de dados, cadastro, pagamento ou integração de IA em tempo de execução.

## Regras de negócio
- RN01: subtotal >= 0 e representável em centavos (valores como 1,001 são rejeitados; zeros à direita não alteram o valor).
- RN02: cliente premium recebe 10% em qualquer subtotal válido, inclusive zero.
- RN03: cliente comum recebe 5% se subtotal >= R$ 200,00; abaixo disso, 0%.
- RN04: descontos não se acumulam; regra premium tem prioridade.
- RN05: desconto = subtotal × taxa, arredondado para duas casas com empate afastando de zero. Total = subtotal − desconto arredondado.

## Critérios de aceitação
| ID | Dado (subtotal, premium) | Então (taxa; desconto; total) | Regra |
|---|---|---|---|
| CA01 | 199,99; não | 0%; 0,00; 199,99 | RN03 |
| CA02 | 200,00; não | 5%; 10,00; 190,00 | RN03 |
| CA03 | 100,00; sim | 10%; 10,00; 90,00 | RN02 |
| CA04 | 200,00; sim | 10%; 20,00; 180,00 | RN02/RN04 |
| CA05 | 0,05; sim | 10%; 0,01; 0,04 | RN05 |
| CA06 | 0,00; não | 0%; 0,00; 0,00 | RN01/RN03 |
| CA07 | -1,00; não | Rejeitar valor | RN01 |
| CA08 | 1,001; não | Rejeitar valor | RN01 |
| CA09 | 250,00; não | 5%; 12,50; 237,50 | RN03 |

## Requisitos técnicos
C#/.NET 10; decimal para moeda; lógica separada da interface; mensagens de entrada inválida; testes automatizados executáveis sem dependências externas. Nenhuma credencial necessária.
