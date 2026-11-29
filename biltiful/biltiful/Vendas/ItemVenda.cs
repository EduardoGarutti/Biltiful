using System.Globalization;

public class ItemVenda
{
    public int VendaId;
    public string ProdutoId;
    public int Quantidade;
    public decimal ValorUnitario;
    public decimal TotalItem;

    public ItemVenda()
    {

    }

    public ItemVenda(int vendaId, string produtoId, int quantidade, decimal valorunitario)
    {
        VendaId = vendaId;
        ProdutoId = produtoId;
        Quantidade = quantidade;
        ValorUnitario = valorunitario;
        TotalItem = quantidade * valorunitario;

    }

    public static List<ItemVenda> CarregarItensVenda(string caminhoArquivo)
    {
        List<ItemVenda> itensVenda = new List<ItemVenda>();

        try
        {
            if (Utils.ValidarCaminho(caminhoArquivo))
            {
                foreach (var item in File.ReadAllLines(caminhoArquivo))
                {
                    ItemVenda iv = new ItemVenda();

                    iv.VendaId = int.Parse(item.Substring(0, 5));
                    iv.ProdutoId = item.Substring(5, 13).Trim();
                    iv.Quantidade = int.Parse(item.Substring(18, 3));

                    iv.ValorUnitario = decimal.Parse(
                        item.Substring(21, 6),
                        CultureInfo.GetCultureInfo("pt-BR")
                    );

                    iv.TotalItem = decimal.Parse(
                        item.Substring(27, 7),
                        CultureInfo.GetCultureInfo("pt-BR")
                    );
                    itensVenda.Add(iv);
                }
            }
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"Erro ao carregar o item venda: {ex.Message}");
        }
        return itensVenda;


    }

    public static ItemVenda CadastrarItemVenda(List<ItemVenda> itensVenda, List<Venda> vendas, List<Produto> produtos, int vendaId, string produtoId, int quantidade)
    {
        foreach (var venda in vendas)
        {
            if (venda.Id == vendaId)
            {
                foreach (var produto in produtos)
                {
                    if (produto.CodigoBarras.Equals(produtoId))
                    {
                        var newItemVenda = new ItemVenda(vendaId, produtoId, quantidade, produto.ValorVenda);
                        return newItemVenda;
                    }
                }
                throw new ArgumentException("Produto não encontrado");
            }
        }
        throw new ArgumentException("Venda nao encontrada");

    }

    public static List<ItemVenda> LocalizarItemVenda(List<ItemVenda> itemVendas, int vendaID, string produtoId)
    {
        var itensEncontrados = new List<ItemVenda>();
        foreach (var item in itemVendas)
        {
            if (item.VendaId == vendaID && item.ProdutoId == produtoId)
            {
                itensEncontrados.Add(item);
            }
        }
        return itensEncontrados;

    }

    public static List<ItemVenda> ListarItensDaVenda(List<ItemVenda> itemVendas, int vendaId)
    {
        var itensdavenda = new List<ItemVenda>();
        foreach (var item in itensdavenda)
        {
            if (item.VendaId == vendaId)
            {
                itensdavenda.Add(item);
            }
        }
        return itensdavenda;

    }

    public static void GravarNoArquivo(List<ItemVenda> itemVendas, string caminhoArquivo)
    {
        try
        {
            if (Utils.ValidarCaminho(caminhoArquivo))
            {
                using (var sw = new StreamWriter(caminhoArquivo))
                {
                    foreach (var item in itemVendas)
                    {
                        sw.WriteLine(
                        $"{item.VendaId.ToString().PadLeft(5, '0')}" +
                       $"{item.ProdutoId.PadRight(13)}" +
                       $"{item.Quantidade.ToString().PadLeft(3, '0')}" +
                       $"{item.ValorUnitario.ToString("F2", CultureInfo.GetCultureInfo("pt-BR")).PadLeft(6)}" +
                       $"{item.TotalItem.ToString("F2", CultureInfo.GetCultureInfo("pt-BR")).PadLeft(7)}");
                    }
                }
            }

        }
        catch (Exception ex)
        {
            throw new ArgumentException($"Erro ao gravar itens: {ex.Message}");
        }
    }

    public override string ToString()
    {
        return $"Venda: {VendaId}\nProduto: {ProdutoId}\nQuantidade: {Quantidade}\nValor Unitário: {ValorUnitario}\nTotal: {TotalItem} ";
    }


}
