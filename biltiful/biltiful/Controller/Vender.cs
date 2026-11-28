
public class Vender
{
    public class VendasMenu
    {


        public static void Cadastrar(List<Venda> vendas, List<Cliente> clientes, List<string> inadimplentes)
        {
            List<ItemVenda> itemVendas = ItemVenda.CarregarItensVenda("");

        int quantidadeDeProdutos = 0;
        bool usuarioQuerContinuar = true;
        try
        {
            Console.WriteLine("Digite o CPF do cliente");
            string cpf = Console.ReadLine();

<<<<<<<<< Temporary merge branch 1
                if (Cliente.LocalizarCliente(clientes, cpf) == -1)
                {
                    throw new Exception("Cliente não encontrando");
                }
                if (Banidos.Localizar(inadimplentes, cpf))
                {
                    throw new Exception("Cliente esta banido");
                }
=========
            List<Produto> produtos = Produto.ProdutoAtivos();
            foreach (Produto prod in produtos)
            {
                Console.WriteLine(prod);
            }

                decimal valorDaVenda = 0;
                List<ItemVenda> produtosDaCompra = new List<ItemVenda>();

            do
            {
                Console.WriteLine("Digite o codigo de barra");
                string codigoDeBarra = Console.ReadLine();

                int indiceProd = Produto.LocalizarProduto(produtos, codigoDeBarra);

                    if (indiceProd == -1)
                    {
                        throw new Exception("Produto não encontrado");
                    }
>>>>>>>>> Temporary merge branch 2

                List<Produto> produtos = Produto.ProdutoAtivos();
                foreach (Produto prod in produtos)
                {
                    Console.WriteLine(prod);
                }

<<<<<<<<< Temporary merge branch 1
                decimal valorDaVenda = 0;
                List<ItemVenda> produtosDaCompra = new List<ItemVenda>();

            do
            {
                Console.WriteLine("Digite o codigo de barra");
                string codigoDeBarra = Console.ReadLine();

                int indiceProd = Produto.LocalizarProduto(produtos, codigoDeBarra);

                    if (indiceProd == -1)
                    {
                        throw new Exception("Produto não encontrado");
                    }

                    Console.WriteLine("Quantidade de venda");
                    int quantVenda = int.Parse(Console.ReadLine());

                    if(quantVenda <= 0)
                    {
                        throw new Exception("Compra não pode ser menor que 0");

                    }

                  
                    if (quantidadeDeProdutos < 3) {
                        Console.WriteLine("Deseja adicionar mais produtos? (s/n)");
                        char resposta = char.Parse(Console.ReadLine().ToLower());

                        if(resposta == 'n')
                        {
                            usuarioQuerContinuar = false;
                        }
                        
                    }
<<<<<<<<< Temporary merge branch 1

                    ItemVenda produtoAtualDaCompra = new ItemVenda();

                    produtoAtualDaCompra.ProdutoId = produtos[indiceProd].CodigoBarras;
                    produtoAtualDaCompra.Quantidade = quantVenda;

                    valorDaVenda += produtoAtualDaCompra.ValorUnitario * quantVenda;

                    produtosDaCompra.Add(produtoAtualDaCompra);

                } while (quantidadeDeProdutos < 3 || usuarioQuerContinuar);

                Venda vendaAtual = Venda.CadastrarVenda(clientes, cpf, valorDaVenda);

                foreach (ItemVenda item in produtosDaCompra) {

                    ItemVenda.CadastrarItemVenda(itemVendas, vendas, produtos,vendaAtual.Id, item.ProdutoId, item.Quantidade);
                        
                }

=========

                    ItemVenda produtoAtualDaCompra = new ItemVenda();

                    produtoAtualDaCompra.ProdutoId = produtos[indiceProd].CodigoBarras;
                    produtoAtualDaCompra.Quantidade = quantVenda;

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

<<<<<<<<< Temporary merge branch 1
        public static void Salvar(List<Venda> vendas, string arquivo)
        {
            try
            {
                Console.WriteLine("Iniciando processo de registro");
                Venda.GravarNoArquivo(vendas, arquivo);
            }
            catch
            {

    public static void ImprimirVendas(List<Venda> vendas)
    {
        Consultar.Consulta(vendas);
    }
}
