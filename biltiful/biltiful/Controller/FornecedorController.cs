using biltiful.Services;
using System.Globalization;

public static class FornecedorController
{

    public static void GerenciarFornecedor(SistemaService allLists)
    {
        while (true)
        {
            var escolha = Utils.CriarMenu(new List<string>(){
                "============FORNECEDOR============\n",
                "[1] - Cadastrar Fornecedor\n",
                "[2] - Consultar Fornecedor\n",
                "[3] - Editar Fornecedor\n",
                "[4] - Excluir Fornecedor\n",
                "[5] - Cadastrar Bloqueado\n",
                "[6] - Remover Bloqueado\n",
                "[0] - Voltar\n",
                "================================\n"
                });

            switch (escolha)
            {
                case '1':
                    CadastrarFornecedor(allLists.Fornecedores);
                    break;
                case '2':
                    ImprimirFornecedor(allLists.Fornecedores);
                    break;
                case '3':
                    EditarFornecedor(allLists.Fornecedores);
                    break;
                case '4':
                    ExcluirFornecedor(allLists.Fornecedores);
                    break;
                case '5':
                    CadastrarBloqueado(allLists.Bloqueados, allLists.Fornecedores);
                    break;
                case '6':
                    RemoverBloqueado(allLists.Bloqueados);
                    break;
                case '0':
                    return;
                default:
                    Console.WriteLine("Opção Invalida!");
                    break;
            }
        }
    }
    public static void CadastrarFornecedor(List<Fornecedor> fornecedores)
    {
        try
        {

            Console.WriteLine("Informe CNPJ do Fornecedor: ");
            string cnpj = Console.ReadLine();

            Console.WriteLine("Informe Razão Social do Fornecedor: ");
            string razaoSocial = Console.ReadLine();

            string[] formatosDeData = { "dd/MM/yyyy", "ddMMyyyy" };
            DateTime dataAbertura;
            string entrada;

            Console.WriteLine("Informe a data de nascimento (dd/MM/yyyy)");
            entrada = Console.ReadLine();


            while (!DateTime.TryParseExact(entrada, formatosDeData, CultureInfo.InvariantCulture, DateTimeStyles.None, out dataAbertura))
            {
                Console.WriteLine("Data no formato Invalido! informe novamente: ");
                entrada = Console.ReadLine();
            }

            fornecedores.Add(Fornecedor.CadastrarFornecedor(fornecedores, cnpj, razaoSocial, dataAbertura.ToString()));
        }
        catch (Exception e)
        {
            Console.WriteLine("Erro: " + e.Message);
            if (Utils.TentarNovamente())
            {
                Console.WriteLine("Reiniciando Processo de Cadastro...");
                CadastrarFornecedor(fornecedores);
            }
        }
    }

    public static void ExcluirFornecedor(List<Fornecedor> fornecedores)
    {
        try
        {
            Console.WriteLine("Informe cnpj do fornecedor: ");
            string cnpj = Console.ReadLine();

            int id = LocalizarFornecedor(fornecedores, cnpj);

            fornecedores[id].AlterarSituacao();
        }
        catch(Exception e)
        {
            Console.WriteLine("Erro: " + e.Message);
            if (Utils.TentarNovamente())
            {
                Console.WriteLine("Reiniciando Processo de Exclusão...");
                ExcluirFornecedor(fornecedores);
            }
        }
    }

    public static void EditarFornecedor(List<Fornecedor> fornecedores)
    {
        try
        {
            Console.WriteLine("Informe cnpj do fornecedor: ");
            string cnpj = Console.ReadLine();

            int id = LocalizarFornecedor(fornecedores, cnpj);

            Console.WriteLine("Informe Razão Social do Fornecedor: ");
            string novaRazaoSocial = Console.ReadLine();

            string[] formatosDeData = { "dd/MM/yyyy", "ddMMyyyy" };
            DateTime novaDataAbertura;
            string entrada;

            Console.WriteLine("Informe a data de nascimento (dd/MM/yyyy)");
            entrada = Console.ReadLine();


            while (!DateTime.TryParseExact(entrada, formatosDeData, CultureInfo.InvariantCulture, DateTimeStyles.None, out novaDataAbertura))
            {
                Console.WriteLine("Data no formato Invalido! informe novamente: ");
                entrada = Console.ReadLine();
            }


            fornecedores[id] = Fornecedor.EditarFornecedor(fornecedores, cnpj, novaRazaoSocial, novaDataAbertura.ToString());
        } catch(Exception e)
        {
            Console.WriteLine("Erro: " + e.Message);
            if (Utils.TentarNovamente())
            {
                Console.WriteLine("Reiniciando Processo de Edição...");
                EditarFornecedor(fornecedores);
            }
        }
    }

    public static void ImprimirFornecedor(List<Fornecedor> fornecedores)
    {
        Consultar.Consulta(fornecedores);
    }

    private static int LocalizarFornecedor(List<Fornecedor> fornecedores, string cnpj)
    {
        int id = Fornecedor.LocalizarFornecedor(fornecedores, cnpj);

        if (id == -1)
            throw new Exception("Fornecedor não encontrado no nosso cadastro!");
        return id;
    }

    public static void CadastrarBloqueado(List<string> bloqueados, List<Fornecedor> fornecedores)
    {
        {
            try
            {
                Console.WriteLine("Informe CPF do Cliente: ");
                string cnpj = Console.ReadLine();

                int id = LocalizarFornecedor(fornecedores, cnpj);

                Banidos.Cadastrar(bloqueados, cnpj, Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "Bloqueados.dat")));
            }
            catch (Exception e)
            {
                Console.WriteLine("Erro: " + e.Message);
                if (Utils.TentarNovamente())
                {
                    Console.WriteLine("Reiniciando Processo de Cadastro...");
                    CadastrarBloqueado(bloqueados, fornecedores);
                }
            }
        }
    }

    public static void RemoverBloqueado(List<string> bloqueados)
    {
        try
        {
            Console.WriteLine("Informe cnpj do cliente a ser removido: ");
            string cpf = Console.ReadLine();

            Banidos.Remover(bloqueados, cpf);
        }
        catch (Exception e)
        {
            Console.WriteLine("Erro: "+ e.Message);
            if (Utils.TentarNovamente())
            {
                RemoverBloqueado(bloqueados);
            }
        }
    } 
}