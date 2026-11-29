using System.Runtime.Intrinsics.X86;

public class Venda
{
    public int Id { get; set; } = 0;
    public DateTime Data { get; set; }
    public string ClienteId { get; set; }
    public decimal ValorTotal { get; set; }  
    
    public Venda()
    {

    }

    public Venda(List<Venda> vendas, string clienteId, decimal valorTotal)
    {
        Id = vendas.Count()+1;
        Data = DateTime.Now;
        ClienteId = clienteId;
        ValorTotal = valorTotal;
    }
    public static List<Venda> CarregarVendas(string caminhoArquivo)
    {
        List<Venda> vendas = new List<Venda>();
        
        try
        {
            if (Utils.ValidarCaminho(caminhoArquivo))

                foreach (var venda in File.ReadAllLines(caminhoArquivo))
                {
                    Venda v = new Venda();
                    v.Id = int.Parse(venda.Substring(0, 5));

                    v.Data = DateTime.ParseExact(
                        venda.Substring(5, 10),
                        "dd/MM/yyyy",
                        System.Globalization.CultureInfo.InvariantCulture
                    );

                    v.ClienteId = venda.Substring(15, 11).Trim();

                    v.ValorTotal = decimal.Parse(
                        venda.Substring(26, 9),
                        System.Globalization.CultureInfo.GetCultureInfo("pt-BR")
                    );

                    vendas.Add(v);
                }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao carregar a venda:{ex.Message}");
        }
        return vendas;

    }
   
    public static Venda CadastrarVenda(List<Venda> vendas, List<Cliente> clientes, string cpf, decimal valor)
    {
       foreach(var cliente in clientes)
        {
            if(cliente.CPF == cpf)
            {
               if(Cliente.EhMenorDeIdade(cliente))
                {
                    throw new ArgumentException("Cliente menor de idade");
                }
                return new Venda(vendas, cpf, valor);
            }
        }
        throw new ArgumentException("Cliente nao encontrado");
    }

    public static int LocalizarVenda(List<Venda> vendas, int id)
    {
       foreach(var venda in vendas)
        {
            if(venda.Id == id)
            {
                return vendas.IndexOf(venda);
            }
        }
        return -1;
    }

    public static void GravarNoArquivo(List<Venda> vendas, string caminhoArquivo)
    {
        try
        {
            if (Utils.ValidarCaminho(caminhoArquivo))
            {
                using (var sw = new StreamWriter(caminhoArquivo))
                {
                    foreach(var venda in vendas)
                    {
                        sw.WriteLine(
                        $"{venda.Id.ToString().PadLeft(5, '0')}" +
                        $"{venda.Data.ToString("dd/MM/yyyy")}" +
                        $"{venda.ClienteId.PadRight(11)}" +
                        $"{venda.ValorTotal.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("pt-BR")).PadLeft(9)}"
                    );
                    }
                }
            }
            
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao gravar o arquivo: {ex.Message}");
        }
    }

    public override string ToString()
    {
        return $" Venda Id: {Id}\nData Da venda:{Data}\nCliente Id:{ClienteId}\nValor Total: {ValorTotal}";
    }
}
