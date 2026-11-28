using biltiful.Controller;
using biltiful.Services;

public class MenuProducao() 
{
    public static void Menu(SistemaService allLists)
    {
        while (true)
        {
            var escolha = Utils.CriarMenu(new List<string>(){
                "============PRODUÇÃO============\n",
                "[1] - Realizar Produção\n",
                "[2] - Consultar Produção\n",
                "[3] - Consultar Produtos\n",
                "[4] - Consultar Matérias Primas\n",
                "[5] - Consultar Histórico de Matérias Primas Gastas\n"
                "[0] - Voltar\n",
                "================================\n"
                });

            switch (escolha)
            {
                case '1':
                    Producao.Cadastrar(allLists.Vendas, allLists.Clientes, allLists.Inadimplentes);
                    break;
                case '2':
                    Vender.ImprimirVendas(allLists.Vendas);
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
