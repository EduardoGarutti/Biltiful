using Microsoft.VisualBasic;
using System.Globalization;
using System.Text.RegularExpressions;

public abstract class EntidadeBase
{

    public DateTime DataUltimaCompra { get; set; } = DateTime.Today;
    public DateTime DataCadastro { get; set; } = DateTime.Today;
    public ESituacao Situacao { get; set; } = ESituacao.A;

    public static bool ValidarNome(string nome)
    {
        if (nome.Length > 50) throw new Exception("O nome possui mais que 50 caracteres");
        if (nome.Length == 0) throw new Exception("O nome está vazio");

        return true;
       
    }

    public static bool ValidarData(string data)
    {
        //Verifica se a string da data recebida correponde a 2 números, uma barra, 2 números, uma barra e 4 números
        bool formatoValido = Regex.IsMatch(data, @"^\d{2}\/\d{2}\/\d{4}$");
        if (!formatoValido) throw new Exception("Data com formato inválido");

        bool dataExiste = DateTime.TryParse(data, out DateTime dataVerificada);
        if (!dataExiste) throw new Exception("Essa data não existe");

        bool dataFutura = DateTime.Now.Date < DateTime.Parse(data).Date;
        if (dataFutura) throw new Exception("Essa data está no futuro, e acredito que você não seja um viajante do tempo");
        
        return true;

    }

    public void AlterarSituacao()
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