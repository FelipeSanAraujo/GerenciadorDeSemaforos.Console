using GerenciadorDeSemaforos.Entities;

namespace GerenciadorDeSemaforos.Services;
internal class OrquestradorService
{
    internal OrquestradorService(List<Semaforo> semaforos)
    {
        Semaforos = semaforos;
    }

    private List<Semaforo> Semaforos { get; set; } = new List<Semaforo>();

    public void AddSemaforo(Semaforo semaforo)
    {
        Semaforos.Add(semaforo);
    }

    private void ResetarSemaforos() 
    {
        foreach (var semaforo in Semaforos)
        {
            semaforo.TrocarCor(CorEnum.Vermelho);
        }
    }

    private void ExibirTodos() 
    {
        Semaforos.OrderBy(s => s.NumeroSemaforo);
        foreach (var item in Semaforos)
        {
            item.ExibirStatus();
            Thread.Sleep(1000);
        }

        Console.WriteLine("\n");
    }

    public void GerenciarSemaforos()
    {
        int sinal = 0;
        while (sinal <= 50)
        {
            foreach (var semaforo in Semaforos)
            {
                ResetarSemaforos();
                semaforo.TrocarCor(CorEnum.Verde);

                while (semaforo.Cor != CorEnum.Vermelho)
                {
                    if (semaforo.Cor == CorEnum.Verde)
                    {
                        ExibirTodos();
                        semaforo.TrocarCor(CorEnum.Amarelo);
                    }
                    else if (semaforo.Cor == CorEnum.Amarelo)
                    {
                        ExibirTodos();
                        semaforo.TrocarCor(CorEnum.Vermelho);
                    }
                }
            }
            sinal++;
        }
    }
}