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
                "[3] - Excluir Venda\n",
                "[4] - Consultar Clientes\n",
                "[5] - Consultar Produtos\n",
                "[0] - Voltar\n",
                "================================\n"
                });

            switch (escolha)
            {
                case '1':
                    Vender.Cadastrar(allLists, allLists.Vendas, allLists.Clientes, allLists.Inadimplentes);
                    break;
                case '2':
                    Vender.ImprimirVendas(allLists.Vendas);
                    break;
                case '5':
                    Vender.ExcluirVenda(allLists);
                    break;
                case '4':
                    ClienteController.ImprimirClientes(allLists.Clientes);
                    break;
                case '5':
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
