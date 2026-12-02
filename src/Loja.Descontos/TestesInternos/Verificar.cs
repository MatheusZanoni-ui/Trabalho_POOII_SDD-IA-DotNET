namespace Loja.Descontos.TestesInternos;

internal static class Verificar
{
    public static void Igual<T>(T esperado, T atual)
    {
        if (!EqualityComparer<T>.Default.Equals(esperado, atual))
            throw new InvalidOperationException($"Esperado: {esperado}; obtido: {atual}");
    }

    public static void Excecao<T>(Action acao, string? parametro = null) where T : Exception
    {
        try
        {
            acao();
        }
        catch (T ex)
        {
            if (parametro is not null)
                Igual(parametro, (ex as ArgumentException)?.ParamName);
            return;
        }
        throw new InvalidOperationException($"Deveria lançar {typeof(T).Name}.");
    }
}
