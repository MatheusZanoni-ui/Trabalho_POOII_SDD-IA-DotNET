namespace Loja.Descontos.Politicas;

public sealed class PoliticaDescontoPremium : IPoliticaDesconto
{
    private const decimal TaxaDesconto = 0.10m;

    public decimal ObterTaxa(decimal subtotal) => TaxaDesconto;
}
