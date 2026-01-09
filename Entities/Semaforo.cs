namespace GerenciadorDeSemaforos.Entities;
internal class Semaforo
{
    public int NumeroSemaforo { get; private set;}
    public CorEnum Cor { get; private set; }

    internal Semaforo(int numeroSemaforo, CorEnum cor)
    {
        NumeroSemaforo = numeroSemaforo;
        Cor = cor;
    }

    public void TrocarCor(CorEnum novaCor)
    {
        Cor = novaCor;
    }

    public void ExibirStatus()
    {
        Console.WriteLine($"Semáforo {NumeroSemaforo} está {Cor}");
    }
}