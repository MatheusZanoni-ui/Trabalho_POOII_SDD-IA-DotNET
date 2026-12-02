using System.Text;
using Loja.Descontos;

Console.OutputEncoding = Encoding.UTF8;
var calculadora = ConfiguracaoDescontos.CriarCalculadora();

if (args.Contains("--test"))
    return Testes.Executar(calculadora, Console.Out);

var interfaceConsole = new InterfaceConsole(calculadora, Console.In, Console.Out);
interfaceConsole.Executar();
return 0;
