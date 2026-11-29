using biltiful.Services;
using System.Globalization;

public static class ClienteController
{
    public static void GerenciarCliente(SistemaService allLists)
    {
        while (true)
        {
            var escolha = Utils.CriarMenu(new List<string>(){
                "============CLIENTE============\n",
                "[1] - Cadastrar Cliente\n",
                "[2] - Consultar Cliente\n",
                "[3] - Editar Cliente\n",
                "[4] - Excluir Cliente\n",
                "[5] - Cadastrar Inadimplente\n",
                "[6] - Remover Inadimplente\n",
                "[0] - Voltar\n",
                "================================\n"
                });

            switch (escolha)
            {
                case '1':
                    CadastrarCliente(allLists.Clientes);
                    break;
                case '2':
                    ImprimirClientes(allLists.Clientes);
                    break;
                case '3':
                    EditarCliente(allLists.Clientes);
                    break;
                case '4':
                    ExcluirCliente(allLists.Clientes);
                    break;
                case '5':
                    CadastrarInadimplente(allLists.Inadimplentes, allLists.Clientes);
                    break;
                case '6':
                    RemoverInadimplente(allLists.Inadimplentes);
                    break;
                case '0':
                    return;
                default:
                    Console.WriteLine("Opção Invalida!");
                    break;
            }
        }
    }
    public static void CadastrarCliente(List<Cliente> clientes)
    {
        try
        {
            Console.WriteLine("Informe CPF do Cliente: ");
            string cpf = Console.ReadLine();

            Console.WriteLine("Informe o nome do Cliente: ");
            string nome = Console.ReadLine();

            string[] formatosDeData = { "dd/MM/yyyy", "ddMMyyyy" };
            DateTime dataNasc;
            string entrada;

            Console.WriteLine("Informe a data de nascimento (dd/MM/yyyy)");
            entrada = Console.ReadLine();


            while (!DateTime.TryParseExact(entrada, formatosDeData, CultureInfo.InvariantCulture, DateTimeStyles.None, out dataNasc))
            {
                Console.WriteLine("Data no formato Invalido! informe novamente: ");
                entrada = Console.ReadLine();
            }

            bool sexoValido = false;
            char sexo = '0';

            while (!sexoValido)
            {
                var opcao = Utils.CriarMenu(new List<string> {
            "[1] - Masculino",
            "[2] - Feminimo",
            });

                switch (opcao)
                {
                    case '1':
                        sexo = 'M';
                        sexoValido = true;
                        break;
                    case '2':
                        sexo = 'F';
                        sexoValido = true;
                        break;
                    default:
                        Console.WriteLine("Sexo Invalido! Informe novamente:");
                        break;
                }
            }

            clientes.Add(Cliente.CadastrarCliente(clientes, cpf, nome, dataNasc.ToString(), sexo));
        }
        catch (Exception e)
        {
            Console.WriteLine("Erro: " + e.Message);
            if (Utils.TentarNovamente())
            {
                Console.WriteLine("Reiniciando Processo de Cadastro...");
                CadastrarCliente(clientes);
            }
        }
    }

    public static void ExcluirCliente(List<Cliente> clientes)
    {
        try
        {
            Console.WriteLine("Informe CPF do cliente que deseja excluir: ");
            string cpf = Console.ReadLine();

            Cliente.ValidarCPF(cpf);

            int id = LocalizarCliente(clientes, cpf);

            clientes[id].AlterarSituacao();
            Console.WriteLine("Cliente Excluido com sucesso!");
        }
        catch (Exception e)
        {
            Console.WriteLine("Erro: " + e.Message);
            if (Utils.TentarNovamente())
            {
                Console.WriteLine("Reiniciando Processo de Exclusão...");
                CadastrarCliente(clientes);
            }
        }
    }

    public static void EditarCliente(List<Cliente> clientes)
    {
        try
        {
            Console.WriteLine("Informe CPF do cliente: ");
            string cpf = Console.ReadLine();

            int id = LocalizarCliente(clientes, cpf);
            Console.WriteLine("Cliente localizado com sucesso!");

            Console.WriteLine("Informe o Novo nome do Cliente: ");
            string nome = Console.ReadLine();

            string[] formatosDeData = { "dd/MM/yyyy", "ddMMyyyy" };
            DateTime dataNasc;
            string entrada;

            Console.WriteLine("Informe a data de nascimento (dd/MM/yyyy)");
            entrada = Console.ReadLine();


            while (!DateTime.TryParseExact(entrada, formatosDeData, CultureInfo.InvariantCulture, DateTimeStyles.None, out dataNasc))
            {
                Console.WriteLine("Data no formato Invalido! informe novamente: ");
                entrada = Console.ReadLine();
            }

            bool sexoValido = false;
            char sexo = '0';

            while (!sexoValido)
            {
                var opcao = Utils.CriarMenu(new List<string> {
            "[1] - Masculino",
            "[2] - Feminimo",
            });

                switch (opcao)
                {
                    case '1':
                        sexo = 'M';
                        sexoValido = true;
                        break;
                    case '2':
                        sexo = 'F';
                        sexoValido = true;
                        break;
                    default:
                        Console.WriteLine("Sexo Invalido! Informe novamente:");
                        break;
                }
            }
            clientes[id] = Cliente.EditarCliente(clientes, cpf, nome, dataNasc.ToString(), sexo);
        }
        catch (Exception e)
        {
            Console.WriteLine("Erro: " + e.Message);
            if (Utils.TentarNovamente())
            {
                Console.WriteLine("Reiniciando Processo de Edição...");
                EditarCliente(clientes);
            }
        }
    }

    public static void ImprimirClientes(List<Cliente> clientes)
    {
        Consultar.Consulta(clientes);
    }

    private static int LocalizarCliente(List<Cliente> c, string cpf)
    {
        int id = Cliente.LocalizarCliente(c, cpf);

        if (id == -1)
            throw new Exception("Cliente não encontrado no nosso Cadastro!");
        return id;
    }

    public static void CadastrarInadimplente(List<string> inadimplentes, List<Cliente> clientes)
    {
        try
        {
            Console.WriteLine("Informe CPF do Cliente: ");
            string cpf = Console.ReadLine();

            int id = LocalizarCliente(clientes, cpf);

            Banidos.Cadastrar(inadimplentes, cpf, Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "Risco.dat")));
        }
        catch (Exception e)
        {
            Console.WriteLine("Erro: " + e.Message);
            if (Utils.TentarNovamente())
            {
                Console.WriteLine("Reiniciando Processo de Cadastro...");
                CadastrarInadimplente(inadimplentes, clientes);
            }
        }
    }

    public static void RemoverInadimplente(List<string> inadimplentes)
    {
        try
        {
            Console.WriteLine("Informe cpf do cliente a ser removido: ");
            string cpf = Console.ReadLine();

            Banidos.Remover(inadimplentes, cpf);
        } catch(Exception e)
        {
            Console.WriteLine("Erro: "+ e.Message);
            if (Utils.TentarNovamente())
            {
                RemoverInadimplente(inadimplentes);
            }
        }
    }
}
