using biltiful.Controller;
using biltiful.Services;

public class MenuVendas() 
{
    public static void Menu(SistemaService allLists)
    {
        while (true)
        {
            var escolha = Utils.CriarMenu(new List<string>(){
                "============PRODUTO============\n",
                "[1] - Realizar Venda\n",
                "[2] - Consultar Venda\n",
                "[3] - Consultar Clientes\n",
                "[4] - Consultar Produtos\n",
                "[0] - Voltar\n",
                "================================\n"
                });

            switch (escolha)
            {
                case '1':
                    Comprar.RealizarCompra(allLists);
                    break;
                case '2':
                    Comprar.ImprimirCompra(allLists.Compras);
                    break;
                case '3':
                    ClienteController.ImprimirClientes(allLists.Clientes);
                    break;
                case '4':
                    ProdutoController.ImprimirProduto(allLists.Produtos);
                    break;
                case '0':
                    return;
                default:
                    Console.WriteLine("Opção Invalida!");
                    break;
            }
        }
    }
}
