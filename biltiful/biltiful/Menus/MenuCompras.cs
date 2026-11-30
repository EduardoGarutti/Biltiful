using biltiful.Controller;
using biltiful.Services;

public class MenuCompras
{
    public static void Menu(SistemaService allLists)
    {
        while (true)
        {
            var escolha = Utils.CriarMenu(new List<string>(){
                "============COMPRAS============\n",
                "[1] - Realizar Compra\n",
                "[2] - Consultar Compra\n",
                "[3] - Consultar Fornecedor\n",
                "[4] - Consultar Materias Primas\n",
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
                    FornecedorController.ImprimirFornecedor(allLists.Fornecedores);
                    break;
                case '4':
                    MateriaPrimaController.ImprimirMateriaPrima(allLists.MateriasPrimas);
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