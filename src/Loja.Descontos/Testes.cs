using Loja.Descontos.TestesInternos;

namespace Loja.Descontos;

internal static class Testes
{
    public static int Executar(CalculadoraDesconto calculadora, TextWriter saida)
    {
        var aceitacao = TestesAceitacao.Criar(calculadora);
        var estrutura = TestesEstrutura.Criar(calculadora);
        int falhasAceitacao = ExecutarCasos(aceitacao, saida);
        saida.WriteLine($"{aceitacao.Length - falhasAceitacao}/{aceitacao.Length} testes passaram.");
        saida.WriteLine("--- Testes adicionais da refatoração ---");
        int falhasEstrutura = ExecutarCasos(estrutura, saida);
        saida.WriteLine($"{estrutura.Length - falhasEstrutura}/{estrutura.Length} testes adicionais passaram.");
        return falhasAceitacao + falhasEstrutura == 0 ? 0 : 1;
    }

    private static int ExecutarCasos(CasoTeste[] casos, TextWriter saida)
    {
        int falhas = 0;
        foreach (var caso in casos)
        {
            try
            {
                caso.Executar();
                saida.WriteLine($"PASS | {caso.Nome}");
            }
            catch (Exception ex)
            {
                falhas++;
                saida.WriteLine($"FAIL | {caso.Nome}: {ex.Message}");
            }
        }
        return falhas;
    }
}
