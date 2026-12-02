namespace Loja.Descontos.Politicas;

public interface IPoliticaDesconto
{
    // Contrato: recebe subtotal válido em centavos e retorna taxa entre 0 e 1.
    decimal ObterTaxa(decimal subtotal);
}
