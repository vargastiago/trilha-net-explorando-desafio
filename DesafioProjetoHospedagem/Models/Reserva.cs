namespace DesafioProjetoHospedagem.Models;

public class Reserva
{
    public List<Pessoa>? Hospedes { get; set; }
    public Suite? Suite { get; set; }
    public int DiasReservados { get; set; }

    public Reserva() { }

    public Reserva(int diasReservados)
    {
        DiasReservados = diasReservados;
    }

    public void CadastrarHospedes(List<Pessoa> hospedes)
    {
        if (Suite is null)
        {
            throw new Exception("Para cadastrar os hóspedes é necessário cadastrar uma suíte.");
        }

        if (Suite.Capacidade >= hospedes.Count)
        {
            Hospedes = hospedes;
        }
        else
        {
            throw new Exception("A quantidade de hóspedes não pode exceder a capacidade da suíte.");
        }
    }

    public void CadastrarSuite(Suite suite)
    {
        Suite = suite;
    }

    public int ObterQuantidadeHospedes()
    {
        if (Hospedes is null)
        {
            return 0;
        }
        return Hospedes.Count;
    }

    public decimal CalcularValorDiaria()
    {
        if (Suite is null)
        {
            throw new Exception("Para calcular o valor da diária é necessário cadastrar uma suíte.");
        }

        decimal valor = DiasReservados * Suite.ValorDiaria;

        if (DiasReservados >= 10)
        {
            valor -= valor * 0.10M;
        }

        return valor;
    }
}
