using Loja.Descontos.Politicas;

namespace Loja.Descontos;

public sealed class CalculadoraDesconto
{
    private readonly IReadOnlyDictionary<CategoriaCliente, IPoliticaDesconto> _politicas;

    public CalculadoraDesconto(IReadOnlyDictionary<CategoriaCliente, IPoliticaDesconto> politicas)
    {
        ArgumentNullException.ThrowIfNull(politicas);
        _politicas = new Dictionary<CategoriaCliente, IPoliticaDesconto>(politicas);
    }

    public Resultado Calcular(decimal subtotal, CategoriaCliente categoria)
    {
        ValidarSubtotal(subtotal);

        if (!_politicas.TryGetValue(categoria, out var politica))
            throw new ArgumentOutOfRangeException(nameof(categoria), "Categoria sem política de desconto.");

        decimal taxa = politica.ObterTaxa(subtotal);
        if (taxa is < 0m or > 1m)
            throw new InvalidOperationException("A taxa de desconto deve estar entre zero e um.");

        decimal desconto = decimal.Round(subtotal * taxa, 2, MidpointRounding.AwayFromZero);
        return new Resultado(taxa, desconto, subtotal - desconto);
    }

    private static void ValidarSubtotal(decimal subtotal)
    {
        if (subtotal < 0m || subtotal != decimal.Round(subtotal, 2))
            throw new ArgumentOutOfRangeException(nameof(subtotal),
                "Subtotal deve ser não negativo e ter precisão de centavos.");
    }
}
