using System.Globalization;

namespace Loja.Descontos;

internal sealed class InterfaceConsole(
    CalculadoraDesconto calculadora, TextReader entrada, TextWriter saida)
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");
    private const NumberStyles FormatoSubtotal =
        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

    public void Executar()
    {
        saida.WriteLine("=== Loja | SDD: cálculo de descontos ===");
        saida.WriteLine("Digite o subtotal em reais (ex.: 200,00). Enter vazio encerra.");

        while (true)
        {
            saida.Write("Subtotal: R$ ");
            string? texto = entrada.ReadLine();
            if (string.IsNullOrWhiteSpace(texto)) return;

            if (!decimal.TryParse(texto, FormatoSubtotal, Cultura, out decimal subtotal))
            {
                saida.WriteLine("Valor inválido. Use vírgula para os centavos.");
                continue;
            }

            saida.Write("Cliente premium? (s/n): ");
            string? resposta = entrada.ReadLine()?.Trim().ToLowerInvariant();
            if (resposta is null) return;
            if (resposta is not ("s" or "n"))
            {
                saida.WriteLine("Informe s ou n.");
                continue;
            }

            var categoria = resposta == "s" ? CategoriaCliente.Premium : CategoriaCliente.Comum;
            ExibirCalculo(subtotal, categoria);
        }
    }

    private void ExibirCalculo(decimal subtotal, CategoriaCliente categoria)
    {
        try
        {
            Resultado resultado = calculadora.Calcular(subtotal, categoria);
            saida.WriteLine(string.Format(Cultura,
                "Taxa: {0:P0} | Desconto: {1:C2} | Total: {2:C2}",
                resultado.Taxa, resultado.Desconto, resultado.Total));
        }
        catch (ArgumentOutOfRangeException ex) when (ex.ParamName == nameof(subtotal))
        {
            saida.WriteLine("Subtotal deve ser não negativo e ter precisão de centavos.");
        }
        saida.WriteLine();
    }
}
