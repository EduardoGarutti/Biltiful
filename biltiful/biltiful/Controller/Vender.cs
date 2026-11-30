using biltiful.Controller;
using biltiful.Services;

public class Vender
{
    public static void Cadastrar(SistemaService allLists, List<Venda> vendas, List<Cliente> clientes, List<string> inadimplentes)
    {
        int quantidadeDeProdutos = 0;
        bool usuarioQuerContinuar = true;
        int[] qntVendido = new int[3];

        try
        {
            Console.WriteLine("Digite o CPF do cliente");
            string cpf = Console.ReadLine();

            if (Cliente.LocalizarCliente(clientes, cpf) == -1)
            {
                throw new Exception("Cliente não encontrando");
            }
            if (Banidos.Localizar(inadimplentes, cpf))
            {
                throw new Exception("Cliente esta banido");
            }

            List<Produto> produtos = Produto.ProdutoAtivos(allLists.Produtos);
            foreach (Produto prod in produtos)
            {
                Console.WriteLine(prod);
            }

            decimal valorDaVenda = 0;
            List<Produto> produtosDaCompra = new List<Produto>();

            do
            {
                Console.WriteLine("Digite o código de barras");
                string codigoDeBarra = Console.ReadLine();

                int indiceProd = Produto.LocalizarProduto(produtos, codigoDeBarra);

                if (indiceProd == null && indiceProd == -1)
                {
                    throw new Exception("Produto não encontrado");
                }

                Console.WriteLine("Digite a Quantidade de venda");
                qntVendido[quantidadeDeProdutos] = int.Parse(Console.ReadLine());

                if (qntVendido[quantidadeDeProdutos] <= 0)
                {
                    throw new Exception("Compra não pode ser menor que 0");

                }
                if (!Utils.TemEstoque(allLists.ItensVenda, qntVendido[quantidadeDeProdutos], allLists.Producoes, codigoDeBarra))
                {
                    var escolha = Utils.CriarMenu(new List<string>(){
                    "Quantidade de produto Indisponivel para venda!\n",
                    "Deseja tentar vender outro produto?\n",
                    "[1] - Sim\n",
                    "[2] - Não\n",
                    });

                    switch (escolha)
                    {
                        case '1':
                            continue; ;
                        case '2':
                            return;
                        default:
                            Console.WriteLine("Opção Invalida! Vendendo outro produto: \n");
                            continue;
                    }
                }

                Produto produtoAtualDaCompra = produtos[indiceProd];
                valorDaVenda += produtoAtualDaCompra.ValorVenda * qntVendido[quantidadeDeProdutos];

                if (quantidadeDeProdutos < 3)
                {
                    var escolha = Utils.CriarMenu(new List<string>(){
                    "Deseja adicionar mais produtos?\n",
                    "[1] - Sim\n",
                    "[2] - Não\n",
                     });

                    switch (escolha)
                    {
                        case '1':
                            usuarioQuerContinuar = true;
                            quantidadeDeProdutos++;
                            break;
                        case '2':
                            usuarioQuerContinuar = false;
                            break;
                        default:
                            Console.WriteLine("Opção Invalida!");
                            break;
                    }
                }

                produtosDaCompra.Add(produtoAtualDaCompra);

            } while (quantidadeDeProdutos < 3 && usuarioQuerContinuar);

            Venda vendaAtual = Venda.CadastrarVenda(vendas, clientes, cpf, valorDaVenda);
            allLists.Vendas.Add(vendaAtual);
            int aux = 0;
            foreach (Produto item in produtosDaCompra)
            {

                allLists.ItensVenda.Add(ItemVenda.CadastrarItemVenda(allLists.ItensVenda, vendas, produtos, vendaAtual.Id, item.CodigoBarras, qntVendido[aux]));
                aux++;
            }
            Console.WriteLine("Venda realizada com sucesso! ");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro: " + ex.Message);
            if (Utils.TentarNovamente())
            {
                Cadastrar(allLists, vendas, clientes, inadimplentes);
            }
        }
    }

    public static void Localizar(List<Venda> vendas)
    {
        try
        {
            Console.WriteLine("Digite o ID da venda que deseja localizar");
            int idvenda = int.Parse(Console.ReadLine());
            int indiceVenda = Venda.LocalizarVenda(vendas, idvenda);

            if (indiceVenda == -1)
                throw new Exception("Venda não Localizada!");
            Console.WriteLine(vendas[indiceVenda]);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro: " + ex.Message);
            if (Utils.TentarNovamente())
            {
                Localizar(vendas);
            }
        }
    }
    public static void ImprimirVendas(List<Venda> vendas)
    {
        Consultar.Consulta(vendas);
    }

    public static void ExcluirVenda(SistemaService allLists)
    {
        try
        {
            Consultar.Imprimir(allLists.Vendas);

            Console.WriteLine("Informe o id da venda que deseja excluir");
            int idDaVenda = int.Parse(Console.ReadLine());
            int indiceVenda = Venda.LocalizarVenda(allLists.Vendas, idDaVenda);
            if (indiceVenda == -1)
            {
                throw new Exception("ID do venda venda não encontrado");
            }
            else
            {
                Venda venda = allLists.Vendas[indiceVenda];
                allLists.Vendas.Remove(venda);
                allLists.ItensVenda.RemoveAll(itemVenda => itemVenda.VendaId == venda.Id);

            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro: " + ex.Message);
            if (Utils.TentarNovamente())
            {
                ExcluirVenda(allLists);
            }
        }

    }

    public static void ListarItensDaVenda(SistemaService allLists)
    {
        try
        {
            Consultar.Imprimir(allLists.Vendas);
            Console.WriteLine("Informe ID da venda: ");
            int id = int.Parse(Console.ReadLine());

            int indice = Venda.LocalizarVenda(allLists.Vendas, id);

            if (indice == -1)
                throw new Exception("Venda não Encontrada! ");

            List<ItemVenda> ItensLocalizados = ItemVenda.ListarItensDaVenda(allLists.ItensVenda, id);
            Consultar.Consulta(ItensLocalizados);
        } catch(Exception e)
        {
            Console.WriteLine("Erro: "+e.Message);
        }
    }
}