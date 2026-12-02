namespace Loja.Descontos.TestesInternos;

internal static class TestesAceitacao
{
    public static CasoTeste[] Criar(CalculadoraDesconto calculadora)
    {
        CasoTeste Calculo(string nome, decimal subtotal, CategoriaCliente categoria, Resultado esperado) =>
            new(nome, () => Verificar.Igual(esperado, calculadora.Calcular(subtotal, categoria)));

        CasoTeste Rejeicao(string nome, decimal subtotal) => new(nome, () =>
            Verificar.Excecao<ArgumentOutOfRangeException>(
                () => calculadora.Calcular(subtotal, CategoriaCliente.Comum), "subtotal"));

        return
        [
            Calculo("CA01 comum abaixo do limite", 199.99m, CategoriaCliente.Comum, new(0m, 0m, 199.99m)),
            Calculo("CA02 comum no limite", 200m, CategoriaCliente.Comum, new(0.05m, 10m, 190m)),
            Calculo("CA03 premium abaixo do limite", 100m, CategoriaCliente.Premium, new(0.10m, 10m, 90m)),
            Calculo("CA04 premium sem acumular", 200m, CategoriaCliente.Premium, new(0.10m, 20m, 180m)),
            Calculo("CA05 arredondamento", 0.05m, CategoriaCliente.Premium, new(0.10m, 0.01m, 0.04m)),
            Calculo("CA06 subtotal zero", 0m, CategoriaCliente.Comum, new(0m, 0m, 0m)),
            Rejeicao("CA07 subtotal negativo", -1m),
            Rejeicao("CA08 precisão inválida", 1.001m),
            Calculo("CA09 comum acima do limite", 250m, CategoriaCliente.Comum, new(0.05m, 12.50m, 237.50m))
        ];
    }
}
