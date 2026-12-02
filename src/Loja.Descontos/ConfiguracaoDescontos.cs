using Loja.Descontos.Politicas;

namespace Loja.Descontos;

internal static class ConfiguracaoDescontos
{
    public static CalculadoraDesconto CriarCalculadora() => new(
        new Dictionary<CategoriaCliente, IPoliticaDesconto>
        {
            [CategoriaCliente.Comum] = new PoliticaDescontoComum(),
            [CategoriaCliente.Premium] = new PoliticaDescontoPremium()
        });
}
