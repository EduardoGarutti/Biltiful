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
                "[5] - Consultar Histórico de Matérias Primas Gastas\n",
                "[6] - Excluir Produção\n",
                "[0] - Voltar\n",
                "================================\n"
                });

            switch (escolha)
            {
                case '1':
                    Produzir.RealizarProducao(allLists, allLists.Producoes, allLists.MateriasPrimas);
                    break;
                case '2':
                    Produzir.ImprimirProducoes(allLists.Producoes);
                    break;
                case '3':
                    ProdutoController.ImprimirProduto(allLists.Produtos);
                    break;
                case '4':
                    MateriaPrimaController.ImprimirMateriaPrima(allLists.MateriasPrimas);
                    break;
                case '5':
                    Produzir.ImprimirHistorico(allLists.ItensProducao);
                    break;
                case '6':
                    Produzir.ExcluirProducao(allLists.ItensProducao,allLists.Producoes); 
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
