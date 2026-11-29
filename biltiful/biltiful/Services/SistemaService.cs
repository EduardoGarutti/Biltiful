
using biltiful.Models;

namespace biltiful.Services;

public class SistemaService
{
    public List<Cliente> Clientes { get; private set; }
    public List<Fornecedor> Fornecedores { get; private set; }
    public List<Produto> Produtos { get; private set; }
    public List<MateriaPrima> MateriasPrimas { get; private set; }
    public List<Producao> Producoes { get; private set; }
    public List<ItemProducao> ItensProducao { get; private set; }
    public List<Compra> Compras { get; private set; }
    public List<ItemCompra> ItensCompra { get; private set; }
    public List<Venda> Vendas { get; private set; }
    public List<ItemVenda> ItensVenda { get; private set; }
    public List<string> Inadimplentes { get; private set; }
    public List<string> Bloqueados { get; private set; }

    public SistemaService()
    { 
        CarregarDados();
    }

    private void CarregarDados()
    {

        string pathInadimplentes = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "Riscos.dat"));
        string pathBloqueados = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "Bloqueados.dat"));
        string pathCompras = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "Compra.dat"));
        string pathVendas = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "Venda.dat"));
        string pathItemCompra = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "ItemCompra.dat"));
        string pathItemVenda = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "ItemVenda.dat"));

        Clientes = Cliente.CarregarClientes();
        Fornecedores = Fornecedor.CarregarFornecedores();
        Producoes = Producao.CarregarProducoes();
        ItensProducao = ItemProducao.CarregarItemProducoes();
        Compras = Compra.CarregarCompras(pathCompras);
        ItensCompra = ItemCompra.CarregarItensCompra(pathItemCompra);
        Produtos = Produto.CarregarProdutos();
        MateriasPrimas = MateriaPrima.CarregarMateriaPrima();
        Inadimplentes = Banidos.CarregarArquivo(pathInadimplentes);
        Bloqueados = Banidos.CarregarArquivo(pathBloqueados);
        Vendas = Venda.CarregarVendas(pathVendas);
        ItensVenda = ItemVenda.CarregarItensVenda(pathItemVenda);
    }

    public void SalvarDados()
    {
        string pathInadimplentes = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "Riscos.dat"));
        string pathBloqueados = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "Bloqueados.dat"));
        string pathCompras = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "Compra.dat"));
        string pathVendas = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "Venda.dat"));
        string pathItemCompra = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "ItemCompra.dat"));
        string pathItemVenda = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "ItemVenda.dat"));

        Cliente.GravarNoArquivo(Clientes);
        Fornecedor.GravarNoArquivo(Fornecedores);
        Produto.GravarNoArquivo(Produtos);
        MateriaPrima.GravarNoArquivo(MateriasPrimas);
        Producao.SalvarArquivoProducao(Producoes);
        ItemProducao.SalvarArquivoItemProducao(ItensProducao);
        Compra.GravarNoArquivo(Compras, pathCompras);
        ItemCompra.GravarNoArquivo(ItensCompra, pathItemCompra);
        Banidos.GravarNoArquivo(Inadimplentes, pathInadimplentes);
        Banidos.GravarNoArquivo(Bloqueados, pathBloqueados);
        Venda.GravarNoArquivo(Vendas, pathVendas);
        ItemVenda.GravarNoArquivo(ItensVenda, pathItemVenda);
    }
}
