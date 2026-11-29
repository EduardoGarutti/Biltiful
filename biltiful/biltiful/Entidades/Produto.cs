using System.ComponentModel.DataAnnotations;
using System.Globalization;
public class Produto
{

    public string CodigoBarras { get; private set; }
    public string Nome { get; private set; }
    public decimal ValorVenda { get; private set; }
    public DateOnly UltimaVenda { get; private set; }
    public DateOnly DataCadastro { get; private set; }
    public ESituacao Situacao { get; private set; }
    //public int QtdDisponivel { get; set; } 

    private static readonly CultureInfo ptBR = new CultureInfo("pt-BR"); //pedi pro amigão para poder formatar com 000,00

    public static readonly string filePath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "dats", "produto.dat"); //sobe 3 niveis de pasta a partir do do bin do projeto

    public Produto()
    {

    }

    public Produto(string nome, decimal valor, string codBarras)
    {
        
        SetNome(nome);
        SetValor(valor);
        validarCodigoBarras(codBarras); //valida e ja insere caso seja válido
        DataCadastro = DateOnly.FromDateTime(DateTime.Now);
        UltimaVenda = DataCadastro;
        Situacao = ESituacao.A;
        
    }

    public static List<Produto> CarregarProdutos() //retorna todos os produtos, ativos e inativos
    {

        List<Produto> lista = new List<Produto>();
        if (!File.Exists(filePath))
            return lista;

        foreach(string linha in File.ReadAllLines(filePath))
        {

            Produto p = new Produto();
            p.Nome = linha.Substring(0, 20);
            p.ValorVenda = decimal.Parse(linha.Substring(20, 6));
            p.CodigoBarras = linha.Substring(26, 13);
            p.DataCadastro = DateOnly.Parse(linha.Substring(39, 10));
            p.UltimaVenda = DateOnly.Parse(linha.Substring(49, 10));
            p.Situacao = Enum.Parse<ESituacao>(linha.Substring(59, 1));

            lista.Add(p);

        }

        return lista;

    }

    public static List<Produto> ProdutoAtivos() // lista todos os produtos Ativos
    {

        var listaAtivos = new List<Produto>();
        var lista = CarregarProdutos();
        foreach (var item in lista)
        {
            if (item.Situacao == ESituacao.A)
            {
                listaAtivos.Add(item);
            }
        }

        return listaAtivos;


    }

    public static List<Produto> ProdutosInativos() //lista todos os produtos Inativos
    {
        var listaInativos = new List<Produto>();
        var lista = CarregarProdutos();
        foreach (var item in lista)
        {
            if(item.Situacao == ESituacao.I)
            {
                listaInativos.Add(item);
            }
        }

        return listaInativos;
    }

    public static Produto CadastrarProduto(List<Produto> produtos, string codigoBarras, string nome, decimal valorVenda)
    {

        foreach(var item in produtos)
        {
            if (codigoBarras == item.CodigoBarras)
                throw new ArgumentException("Ja existe um codigo de barras igual a este");
        }


        var produto = new Produto(nome, valorVenda, codigoBarras);

        //File.AppendAllText(filePath, produto.ToStringFile() + Environment.NewLine);

        return produto;



    }

    public static int LocalizarProduto(List<Produto> produtos, string codigoBarras)
    {
        foreach(var item in produtos) // percorre a lista e retorna o indice do produto caso encontre um com esse codigo de barras
        {
            if(codigoBarras == item.CodigoBarras)
            {
                return produtos.IndexOf(item);
            }
        }

        return -1; // caso não encontre retorna -1
    }

    public static Produto EditarProduto(string codigoBarras, string novoNome, decimal novoValorVenda)
    {
        var lista = CarregarProdutos();

        foreach(var item in lista)
        {

            if (codigoBarras == item.CodigoBarras)
            {
                item.Nome = novoNome;
                item.ValorVenda = novoValorVenda;

                return item;
            }

        }

        throw new ArgumentException("Produto não encontrado");

    }

    public void AlterarSituacao(string codigoBarras)
    {
        var lista = CarregarProdutos(); 

        foreach (var item in lista)
        {
            if(item.CodigoBarras == codigoBarras)
            {

                if(Situacao == ESituacao.A)
                {
                    Situacao = ESituacao.I;
                }
                else
                {
                    Situacao = ESituacao.A;
                }
            }
        }


    }

    void SetNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("nome nao pode ser nulo");

        if (nome.Length > 20)
        {
            throw new Exception("nome não pode ultrapassar 20 caracteres");
        }

        Nome = nome;

    }

    void SetValor(decimal valor)
    {

        if (valor <= 0 || valor >= 1000)
            throw new ArgumentException("valor deve estar entre 0,001 e 999,99");   
        
            this.ValorVenda = valor;
            
    }

    public static void GravarNoArquivo(List<Produto> produtos)
    {

        var writer = new StreamWriter(filePath, true);
        File.WriteAllText(filePath, "");
        foreach (var produto in produtos)
        {
            string informacoes = produto.ToFile();
            writer.WriteLine(informacoes);
        }

        writer.Close();

    }

    public string ToFile()
    {
        return $"{Nome.PadRight(20)}{ValorVenda.ToString("000.00", ptBR)}{CodigoBarras}{UltimaVenda}{DataCadastro}{Situacao}";
    }


    private bool validarCodigoBarras(string codigoBarras)
    {
        int[] vetor = new int[12];

        for(int i = 0; i < vetor.Length; i++)
        {
            vetor[i] = int.Parse(codigoBarras.Substring(i, i+1)); // percorre a string e vai salvando e convertendo
                                                                  // carcter por carcter dentro de um vetor inteiro
        }

        //for para percorrer o vetor e multiplicar os valores
        //posição par por 3 e impar por 1

        int somaValores = 0;
        int multiplicacao;

        for (int i = 0; i < vetor.Length; i++)
        {
            if (i % 2 == 0) //validação parece estar ao contrário, mas na verdade na regra a posição inicial é um
                            //e no vetor é 0; 
            {
                multiplicacao = vetor[i] * 1;
            }
            else
            {
                multiplicacao = vetor[i] * 3;
            }

            somaValores += multiplicacao;
        }

        int resto = somaValores % 10; //pega o resto dessa divisão
        int proximoMultiploDez;

        if(resto == 0) // se o resto da divisão for igual a zero essa soma ja é multipla de 10
        {
            proximoMultiploDez = somaValores;
        }
        else //senão pega quanto falta e soma com o numero para achar o proximo numero;
        {
            int quantoFalta = 10 - resto;

            proximoMultiploDez = somaValores + quantoFalta;
        }

        int digitoVerificacao = proximoMultiploDez - somaValores;
        int ultimoDigitoCodigo = int.Parse(codigoBarras.Substring(12, 13));
        if(digitoVerificacao == ultimoDigitoCodigo)
        {
            CodigoBarras = codigoBarras;
            return true;
        }
        else
        {
            throw new Exception("Código de barras inválido");
        }


    }

    public override string ToString()
    {
        return $"""
            Nome Matéria-Prima: {Nome}
            Valor: R$ {ValorVenda}
            Código de Barras: {CodigoBarras}
            Data de Cadastro: {DataCadastro}
            Data da última Venda: {UltimaVenda}
            Situação: {Situacao}
            """;
    }


}