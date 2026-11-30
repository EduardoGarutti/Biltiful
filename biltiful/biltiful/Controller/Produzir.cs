using biltiful.Services;
using System.Text.RegularExpressions;

public class Produzir()
{
    public static void RealizarProducao(SistemaService allLists, List<Producao> producoes, List<MateriaPrima> materiasPrimas)
    {
        try
        {
            string codigoDeBarras;
            string comecoValido;
            do
            {
                Console.WriteLine("Informe Codigo de Barras do produto(Começando obrigatóriamente com 789): ");
                codigoDeBarras = Console.ReadLine();

                codigoDeBarras = Regex.Replace(codigoDeBarras, @"[^a-zA-Z0-9]", "");
                comecoValido = codigoDeBarras.Substring(0, 3);
            } while (codigoDeBarras.Length != 13 || !comecoValido.Equals("789"));

            if (Produto.LocalizarProduto(Produto.ProdutoAtivos(allLists.Produtos), codigoDeBarras) == -1)
            {
                throw new Exception("Produto não encontrado");
            }

            Console.WriteLine("Informe a quantidade que deseja produzir:");

            bool quantidadeValida = int.TryParse(Console.ReadLine(), out var quantidade);

            if (!quantidadeValida)
            {
                throw new Exception ("Informe uma Quantidade Válida");         
            }
            if (quantidade <= 0 || quantidade > 99999)
            {
                throw new Exception("Quantidade deve ser maior que zero e menor que 99999");
            }

            Producao producao = Producao.CadastrarProducao(producoes, codigoDeBarras, quantidade);
            Console.WriteLine("Informe quantas Matérias primas o produto utiliza:");

            bool quantidadeMPValida = int.TryParse(Console.ReadLine(), out var quantidadeMP);

            if (!quantidadeMPValida)
            {
                throw new Exception("Informe uma Quantidade Válida");
            }

            while (quantidadeMP <= 0 || quantidadeMP > 99999)
            {
                Console.WriteLine("A Quantidade deve ser maior que 0 e no máximo 99.999!");
                quantidadeMPValida = int.TryParse(Console.ReadLine(), out quantidadeMP);
            }

            for (int i = 1; i <= quantidadeMP;)
            {
                Console.WriteLine($"Informe o Codigos da {i}ª Materia Prima utilizada por esse produto:");
                string idMateriaPrima = Console.ReadLine();
                if (MateriaPrima.LocalizarMateria(MateriaPrima.ListarMateriasPrimasAtivas(materiasPrimas), idMateriaPrima) != -1)
                {
                    Console.WriteLine($"Informe a Quantidade da {i}ª Materia Prima utilizada por esse produto:");
                    int quantidadeMateria = int.Parse(Console.ReadLine());

                    if(Utils.QuantidadeDisponivelParaProducao(allLists.ItensProducao, quantidadeMateria * quantidade, idMateriaPrima, allLists.ItensCompra))
                    {
                        allLists.ItensProducao.Add(ItemProducao.CadastrarItemProducao(producao, idMateriaPrima, quantidadeMateria));
                        i++;
                    }
                    else
                    {
                        Console.WriteLine("Não possuimos essa quantidade de Matéria Prima em estoque!");
                        if (!Utils.TentarNovamente()) throw new Exception("falta de matéria prima necessária");
                    }
                }
                else
                {
                    Console.WriteLine("Informe um código de Matéria Prima Válido!");
                }
            }
            allLists.Producoes.Add(Producao.CadastrarProducao(allLists.Producoes, codigoDeBarras, quantidade));
            Console.WriteLine("Produção Realizada com sucesso!");
        }
        catch (Exception ex)
        {
            
            Console.WriteLine($"Ocorreu um erro ao Realizar Produção: {ex.Message}");
            if (Utils.TentarNovamente())
            {
                RealizarProducao(allLists, producoes, materiasPrimas);
            }
        }

    }

    public static void ImprimirProducoes(List<Producao> producoes)
    {
        Consultar.Consulta(producoes);
    }

    public static void ImprimirHistorico(List<ItemProducao> itens)
    {
        Consultar.Consulta(itens);
    }
    public static void ExcluirProducao(List<ItemProducao> itensProducao, List<Producao> producoes)
    {
        try
        {
            Console.WriteLine("Digite o Id da Produção que deseja excluir:");
            int id = int.Parse(Console.ReadLine());
            Producao.ExcluirProducao(itensProducao, producoes,id);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro: " + ex.Message);
            if (Utils.TentarNovamente())
            {
                ExcluirProducao(itensProducao, producoes);
            }
        }
    }
}