namespace Loja.Descontos.Politicas;

public sealed class PoliticaDescontoComum : IPoliticaDesconto
{
    private const decimal SubtotalMinimo = 200m;
    private const decimal TaxaDesconto = 0.05m;

    public decimal ObterTaxa(decimal subtotal) =>
        subtotal >= SubtotalMinimo ? TaxaDesconto : 0m;
}
