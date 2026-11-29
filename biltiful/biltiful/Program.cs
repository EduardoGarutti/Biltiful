using biltiful.Menus;
using biltiful.Repositories;
using biltiful.Services;

SistemaService allLists = new SistemaService();
string arquivo = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "Usuarios.dat"));

var auth = new AutenticacaoService(new UsuarioRepositorio(arquivo));
var menu = new MenuPrincipal(new AutorizacaoService());

while (true)
{
    Console.Clear();
    Console.WriteLine("=== BILTIFUL ===\nDigite SAIR no login para encerrar.\n");
    Console.Write("Login: ");
    var login = Console.ReadLine() ?? "";

    if (login.Equals("SAIR", StringComparison.OrdinalIgnoreCase))
    {
        allLists.SalvarDados();
        break;
    }
    Console.Write("Senha: ");
    var senha = Console.ReadLine() ?? "";

    try
    {
        var u = auth.Autenticar(login, senha);
        if (u is null)
        {
            Console.WriteLine("Login ou senha inválidos.\nPressione ENTER.");
            Console.ReadLine();
            continue;
        }
        menu.Exibir(u, allLists);
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine(ex.Message);
        Console.ReadLine();
    }
}