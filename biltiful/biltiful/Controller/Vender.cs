
namespace biltiful

{
    public class VendasMenu
    {


            List<Produto> produtos = Produto.ProdutoAtivos();
            foreach (Produto prod in produtos)
            {
                Console.WriteLine(prod);
            }

                decimal valorDaVenda = 0;
                List<ItemVenda> produtosDaCompra = new List<ItemVenda>();

            int quantidadeDeProdutos = 0;
            bool usuarioQuerContinuar = true;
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

                    if (indiceProd == -1)
                    {
                        throw new Exception("Produto não encontrado");
                    }

                decimal valorDaVenda = 0;
                List<ItemVenda> produtosDaCompra = new List<ItemVenda>();

                do
                {
                    Console.WriteLine("Digite o codigo de barra");
                    string codigoDeBarra = Console.ReadLine();

                    int indiceProd = Produto.LocalizarProduto(produtos, codigoDeBarra);

                  
                    if (quantidadeDeProdutos < 3) {
                        Console.WriteLine("Deseja adicionar mais produtos? (s/n)");
                        char resposta = char.Parse(Console.ReadLine().ToLower());

                        if(resposta == 'n')
                        {
                            usuarioQuerContinuar = false;
                        }
                        
                    }

                    ItemVenda produtoAtualDaCompra = new ItemVenda();

                    produtoAtualDaCompra.ProdutoId = produtos[indiceProd].CodigoBarras;
                    produtoAtualDaCompra.Quantidade = quantVenda;

                    valorDaVenda += produtoAtualDaCompra.ValorUnitario * quantVenda;

                    produtosDaCompra.Add(produtoAtualDaCompra);

                    }

                  
                    if (quantidadeDeProdutos < 3) {
                        Console.WriteLine("Deseja adicionar mais produtos? (s/n)");
                        char resposta = char.Parse(Console.ReadLine().ToLower());

                foreach (ItemVenda item in produtosDaCompra) {

                    ItemVenda.CadastrarItemVenda(itemVendas, vendas, produtos,vendaAtual.Id, item.ProdutoId, item.Quantidade);
                        
                }

                Console.WriteLine("Comprar realizada");

            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
                if (Utils.TentarNovamente())
                {
                    Cadastrar(vendas, clientes, inadimplentes);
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
}
