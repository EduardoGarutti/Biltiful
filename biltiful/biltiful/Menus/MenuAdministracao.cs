using biltiful.Controller;
using biltiful.Services;

public class MenuAdministracao 
{
    public static void Menu(SistemaService allLists)
    {
        while (true)
        {
            var escolha = Utils.CriarMenu(new List<string>(){
                "=========ADMINISTRADOR=========\n",
                "[1] - Gerenciar Cliente\n",
                "[2] - Gerenciar Fornecedor\n",
                "[3] - Gerenciar Produtos\n",
                "[4] - Gerenciar Matérias-Primas\n",
                "[5] - Consultar Inadimplentes\n",
                "[6] - Consultar Bloqueados\n",
                "[0] - Voltar\n",
                "================================\n"
                });

            switch (escolha)
            {
                case '1':
                    ClienteController.GerenciarCliente(allLists);
                    break;
                case '2':
                    FornecedorController.GerenciarFornecedor(allLists);
                    break;
                case '3':
                    ProdutoController.GerenciarProduto(allLists);
                    break;
                case '4':
                    MateriaPrimaController.GerenciarMateriaPrima(allLists);
                    break;
                case '5':
                    Consultar.Consulta(Cliente.ClientesInadimplentes(allLists.Clientes, allLists.Inadimplentes));
                    break;
                case '6':
                    Consultar.Consulta(Fornecedor.FornecedoresBloqueados(allLists.Fornecedores, allLists.Bloqueados));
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
