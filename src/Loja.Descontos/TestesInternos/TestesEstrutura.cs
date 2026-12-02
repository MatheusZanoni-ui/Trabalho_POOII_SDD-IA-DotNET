using Loja.Descontos.Politicas;

namespace Loja.Descontos.TestesInternos;

internal static class TestesEstrutura
{
    public static CasoTeste[] Criar(CalculadoraDesconto calculadora) =>
    [
        new("EX01 substituição da política sem alterar a calculadora", () =>
            Verificar.Igual(new Resultado(0.20m, 20m, 80m),
                CriarComPolitica(0.20m).Calcular(100m, CategoriaCliente.Comum))),
        new("EX02 rejeita política fora do contrato", () =>
            Verificar.Excecao<InvalidOperationException>(() =>
                CriarComPolitica(1.01m).Calcular(100m, CategoriaCliente.Comum))),
        new("EX03 premium com subtotal zero", () =>
            Verificar.Igual(new Resultado(0.10m, 0m, 0m),
                calculadora.Calcular(0m, CategoriaCliente.Premium))),
        new("EX04 subtotal com zeros decimais à direita", () =>
            Verificar.Igual(new Resultado(0.05m, 10m, 190m),
                calculadora.Calcular(200.000m, CategoriaCliente.Comum))),
        new("EX05 categoria sem política", () =>
            Verificar.Excecao<ArgumentOutOfRangeException>(() =>
                calculadora.Calcular(100m, (CategoriaCliente)99), "categoria")),
        new("EX06 interface de console sem entrada real", () =>
        {
            using var entrada = new StringReader("200,00\ns\n\n");
            using var saida = new StringWriter();
            new InterfaceConsole(calculadora, entrada, saida).Executar();
            Verificar.Igual(true, saida.ToString().Contains("180,00", StringComparison.Ordinal));
        })
    ];

    private static CalculadoraDesconto CriarComPolitica(decimal taxa) => new(
        new Dictionary<CategoriaCliente, IPoliticaDesconto>
        {
            [CategoriaCliente.Comum] = new PoliticaFixa(taxa)
        });

    private sealed class PoliticaFixa(decimal taxa) : IPoliticaDesconto
    {
        public decimal ObterTaxa(decimal subtotal) => taxa;
    }
}
